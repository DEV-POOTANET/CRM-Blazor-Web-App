using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace CRM.Pages;

public class EmployeeBase : ComponentBase
{
    protected List<Employee> Employees { get; set; } = new();
    protected List<Employee> FilteredEmployees { get; set; } = new();
    public Employee employee = new Employee();
    public bool showForm = false;
    public bool isLoading = false;
    public bool showPassword = false;
    public string searchTerm = "";
    public string roleFilter = "";

    // Validation
    protected Dictionary<string, string> validationErrors = new();

    [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await LoadEmployeesAsync();
    }
    

    public void NewEmployee()
    {
        employee = new Employee();
        validationErrors.Clear();
        showForm = true;
        StateHasChanged();
    }

    public void EditEmployee(Employee emp)
    {
        employee = new Employee
        {
            EmployeeId = emp.EmployeeId,
            Name = emp.Name,
            Email = emp.Email,
            Phone = emp.Phone,
            Role = emp.Role,
            Username = emp.Username,
            Password = "", 
            ConfirmPassword = ""
        };
        validationErrors.Clear();
        showForm = true;
        StateHasChanged();
    }

    public void HideForm()
    {
        showForm = false;
        employee = new Employee();
        validationErrors.Clear();
        showPassword = false;
        StateHasChanged();
    }

    public void TogglePasswordVisibility()
    {
        showPassword = !showPassword;
        StateHasChanged();
    }

    protected string GetValidationClass(string fieldName)
    {
        if (validationErrors.ContainsKey(fieldName))
            return "is-invalid";

        return "";
    }

    protected void FilterEmployees()
    {
        FilteredEmployees = Employees.Where(emp =>
            (string.IsNullOrEmpty(searchTerm) ||
             emp.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
             emp.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
             emp.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(roleFilter) || emp.Role == roleFilter)
        ).ToList();

        StateHasChanged();
    }

    private async Task LoadEmployeesAsync()
    {
        try
        {
            isLoading = true;
            StateHasChanged();

            Employees.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT employeeid, name, email, phone, role, username FROM employee ORDER BY employeeid",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Employees.Add(new Employee
                {
                    EmployeeId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Role = reader.GetString(4),
                    Username = reader.GetString(5)
                });
            }

            FilteredEmployees = new List<Employee>(Employees);
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load employees", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private bool ValidateEmployee()
    {
        validationErrors.Clear();

        // Name validation
        if (string.IsNullOrWhiteSpace(employee.Name))
            validationErrors["Name"] = "Name is required";
        else if (employee.Name.Length > 100)
            validationErrors["Name"] = "Name cannot exceed 100 characters";

        // Email validation
        if (string.IsNullOrWhiteSpace(employee.Email))
            validationErrors["Email"] = "Email is required";
        else if (!IsValidEmail(employee.Email))
            validationErrors["Email"] = "Invalid email format";
        else if (employee.Email.Length > 150)
            validationErrors["Email"] = "Email cannot exceed 150 characters";

        // Phone validation
        if (!string.IsNullOrWhiteSpace(employee.Phone) && employee.Phone.Length > 20)
            validationErrors["Phone"] = "Phone cannot exceed 20 characters";

        // Role validation
        if (string.IsNullOrWhiteSpace(employee.Role))
            validationErrors["Role"] = "Role is required";
        else if (!EmployeeRoles.Roles.Contains(employee.Role))
            validationErrors["Role"] = "Invalid role selected";

        // Username validation
        if (string.IsNullOrWhiteSpace(employee.Username))
            validationErrors["Username"] = "Username is required";
        else if (employee.Username.Length > 50)
            validationErrors["Username"] = "Username cannot exceed 50 characters";

        // Password validation (only for new employees or when password is provided for updates)
        if (employee.EmployeeId == 0 || !string.IsNullOrEmpty(employee.Password))
        {
            if (string.IsNullOrWhiteSpace(employee.Password))
                validationErrors["Password"] = "Password is required";
            else if (employee.Password.Length < 6)
                validationErrors["Password"] = "Password must be at least 6 characters";
            else if (employee.Password.Length > 255)
                validationErrors["Password"] = "Password cannot exceed 255 characters";

            if (employee.Password != employee.ConfirmPassword)
                validationErrors["ConfirmPassword"] = "Passwords do not match";
        }

        return validationErrors.Count == 0;
    }

    private async Task<bool> CheckUniqueConstraints()
    {
        try
        {
            using var conn = new MyConnection().GetConnection();

            // Check unique email
            using var emailCmd = conn.CreateCommand();
            emailCmd.CommandText = employee.EmployeeId == 0
                ? "SELECT COUNT(*) FROM employee WHERE email = @email"
                : "SELECT COUNT(*) FROM employee WHERE email = @email AND employeeid != @id";
            emailCmd.Parameters.AddWithValue("email", employee.Email);
            if (employee.EmployeeId != 0)
                emailCmd.Parameters.AddWithValue("id", employee.EmployeeId);

            var emailCount = Convert.ToInt32(await emailCmd.ExecuteScalarAsync());
            if (emailCount > 0)
            {
                validationErrors["Email"] = "Email address already exists";
                return false;
            }

            // Check unique username
            using var usernameCmd = conn.CreateCommand();
            usernameCmd.CommandText = employee.EmployeeId == 0
                ? "SELECT COUNT(*) FROM employee WHERE username = @username"
                : "SELECT COUNT(*) FROM employee WHERE username = @username AND employeeid != @id";
            usernameCmd.Parameters.AddWithValue("username", employee.Username);
            if (employee.EmployeeId != 0)
                usernameCmd.Parameters.AddWithValue("id", employee.EmployeeId);

            var usernameCount = Convert.ToInt32(await usernameCmd.ExecuteScalarAsync());
            if (usernameCount > 0)
            {
                validationErrors["Username"] = "Username already exists";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Validation Error", $"Error checking unique constraints: {ex.Message}");
            return false;
        }
    }

    public async Task SaveEmployee()
    {
        if (!ValidateEmployee())
        {
            StateHasChanged();
            return;
        }

        if (!await CheckUniqueConstraints())
        {
            StateHasChanged();
            return;
        }

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            if (employee.EmployeeId == 0)
            {
                // Insert new employee
                cmd.CommandText = @"
                    INSERT INTO employee(name, email, phone, role, username, password) 
                    VALUES (@name, @email, @phone, @role, @username, @password)";
                cmd.Parameters.AddWithValue("password", HashPassword(employee.Password));
            }
            else
            {
                // Update existing employee
                if (!string.IsNullOrEmpty(employee.Password))
                {
                    // Update with new password
                    cmd.CommandText = @"
                        UPDATE employee 
                        SET name = @name, email = @email, phone = @phone, 
                            role = @role, username = @username, password = @password 
                        WHERE employeeid = @id";
                    cmd.Parameters.AddWithValue("password", HashPassword(employee.Password));
                }
                else
                {
                    // Update without changing password
                    cmd.CommandText = @"
                        UPDATE employee 
                        SET name = @name, email = @email, phone = @phone, 
                            role = @role, username = @username 
                        WHERE employeeid = @id";
                }

                cmd.Parameters.AddWithValue("id", employee.EmployeeId);
            }

            cmd.Parameters.AddWithValue("name", employee.Name);
            cmd.Parameters.AddWithValue("email", employee.Email);
            cmd.Parameters.AddWithValue("phone", employee.Phone ?? "");
            cmd.Parameters.AddWithValue("role", employee.Role);
            cmd.Parameters.AddWithValue("username", employee.Username);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                string action = employee.EmployeeId == 0 ? "added" : "updated";
                await ShowSuccessAlert("Success!", $"Employee {action} successfully!");

                HideForm();
                await LoadEmployeesAsync();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to save employee. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while saving: {ex.Message}");
        }
    }

    public async Task DeleteEmployee(int id)
    {
        var emp = Employees.FirstOrDefault(e => e.EmployeeId == id);
        if (emp == null) return;

        // Show confirmation dialog
        bool confirmed = await ShowConfirmationAlert(
            "Delete Employee",
            $"Are you sure you want to delete employee '{emp.Name}'? This action cannot be undone!",
            "Yes, Delete",
            "Cancel"
        );

        if (!confirmed) return;

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM employee WHERE employeeid = @id";
            cmd.Parameters.AddWithValue("id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Employees.RemoveAll(e => e.EmployeeId == id);
                FilterEmployees();
                await ShowSuccessAlert("Deleted!", "Employee has been deleted successfully.");
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to delete employee. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while deleting: {ex.Message}");
        }
    }

    #region Helper Methods

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    #endregion
    

    private async Task ShowSuccessAlert(string title, string message)
    {
        await JSRuntime.InvokeVoidAsync("Swal.fire", new
        {
            title = title,
            text = message,
            icon = "success",
            confirmButtonText = "OK",
            confirmButtonColor = "#28a745",
            timer = 3000,
            timerProgressBar = true
        });
    }
    
    private async Task ShowErrorAlert(string title, string message)
    {
        await JSRuntime.InvokeVoidAsync("Swal.fire", new
        {
            title = title,
            text = message,
            icon = "error",
            confirmButtonText = "OK",
            confirmButtonColor = "#dc3545"
        });
    }
    
    private async Task<bool> ShowConfirmationAlert(string title, string message, string confirmText, string cancelText)
    {
        var result = await JSRuntime.InvokeAsync<dynamic>("Swal.fire", new
        {
            title = title,
            text = message,
            icon = "warning",
            showCancelButton = true,
            confirmButtonColor = "#dc3545",
            cancelButtonColor = "#6c757d",
            confirmButtonText = confirmText,
            cancelButtonText = cancelText,
            reverseButtons = true
        });

        return result.GetProperty("isConfirmed").GetBoolean();
    }

}