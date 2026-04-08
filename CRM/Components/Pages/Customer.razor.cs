using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;
using System.ComponentModel.DataAnnotations;

namespace CRM.Pages;

public class CustomerBase : ComponentBase
{
    protected List<Customer> Customers { get; set; } = new();
    public Customer customer = new Customer();
    public bool showForm = false;
    public bool isLoading = false;
    
    [Inject]
    protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await LoadCustomersAsync();
     
    }



    public void NewCustomer()
    {
        customer = new Customer();
        showForm = true;
        StateHasChanged();
    }

    public void EditCustomer(Customer c)
    {
        customer = new Customer
        {
            CustomerId = c.CustomerId,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            Address = c.Address,
            Category = c.Category
        };
        showForm = true;
        StateHasChanged();
    }

    public void HideForm()
    {
        showForm = false;
        customer = new Customer();
        StateHasChanged();
    }

    private async Task LoadCustomersAsync()
    {
        try
        {
            isLoading = true;
            StateHasChanged();
            
            Customers.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT customerid, name, email, phone, address, category FROM customers ORDER BY customerid", 
                conn);
            
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Customers.Add(new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Phone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Address = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Category = reader.IsDBNull(5) ? "" : reader.GetString(5)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load customers", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    public async Task SaveCustomer()
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(customer.Name))
        {
            await ShowWarningAlert("Validation Error", "Customer name is required!");
            return;
        }

        // Validate email format if provided
        if (!string.IsNullOrWhiteSpace(customer.Email) && !IsValidEmail(customer.Email))
        {
            await ShowWarningAlert("Validation Error", "Please enter a valid email address!");
            return;
        }

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            if (customer.CustomerId == 0)
            {
                // Insert new customer
                cmd.CommandText = @"
                    INSERT INTO Customers(Name, Email, Phone, Address, Category) 
                    VALUES (@name, @email, @phone, @address, @category)";
            }
            else
            {
                // Update existing customer
                cmd.CommandText = @"
                    UPDATE Customers 
                    SET Name = @name, Email = @email, Phone = @phone, 
                        Address = @address, Category = @category 
                    WHERE CustomerId = @id";
                cmd.Parameters.AddWithValue("id", customer.CustomerId);
            }

            cmd.Parameters.AddWithValue("name", customer.Name ?? "");
            cmd.Parameters.AddWithValue("email", customer.Email ?? "");
            cmd.Parameters.AddWithValue("phone", customer.Phone ?? "");
            cmd.Parameters.AddWithValue("address", customer.Address ?? "");
            cmd.Parameters.AddWithValue("category", customer.Category ?? "");

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                string action = customer.CustomerId == 0 ? "added" : "updated";
                await ShowSuccessAlert("Success!", $"Customer {action} successfully!");
                
                HideForm();
                await LoadCustomersAsync();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to save customer. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while saving: {ex.Message}");
        }
    }

    public async Task DeleteCustomer(int id)
    {
        var customer = Customers.FirstOrDefault(c => c.CustomerId == id);
        if (customer == null) return;

        // Show confirmation dialog
        bool confirmed = await ShowConfirmationAlert(
            "Delete Customer", 
            $"Are you sure you want to delete '{customer.Name}'? This action cannot be undone!",
            "Yes, Delete",
            "Cancel"
        );

        if (!confirmed) return;

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Customers WHERE CustomerId = @id";
            cmd.Parameters.AddWithValue("id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Customers.RemoveAll(c => c.CustomerId == id);
                await ShowSuccessAlert("Deleted!", "Customer has been deleted successfully.");
                StateHasChanged();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to delete customer. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while deleting: {ex.Message}");
        }
    }

    #region SweetAlert Methods
    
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

    private async Task ShowWarningAlert(string title, string message)
    {
        await JSRuntime.InvokeVoidAsync("Swal.fire", new
        {
            title = title,
            text = message,
            icon = "warning",
            confirmButtonText = "OK",
            confirmButtonColor = "#ffc107"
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

    private async Task ShowInfoAlert(string title, string message)
    {
        await JSRuntime.InvokeVoidAsync("Swal.fire", new
        {
            title = title,
            text = message,
            icon = "info",
            confirmButtonText = "OK",
            confirmButtonColor = "#17a2b8"
        });
    }

    #endregion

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

    #endregion
}