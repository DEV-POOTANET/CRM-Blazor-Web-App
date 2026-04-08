using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;

namespace CRM.Pages;

public class ActivityBase : ComponentBase
{
    protected List<Activitys> Activities { get; set; } = new();
    protected List<Customer> Customers { get; set; } = new();
    protected Activitys activity = new Activitys();
    protected bool showForm = false;
    protected bool isLoading = false;

    [Inject]
    protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await Task.WhenAll(LoadCustomersAsync(), LoadActivitiesAsync());
    }

    public void NewActivity()
    {
        activity = new Activitys
        {
            Date = DateTime.Now // Set default to current date and time
        };
        showForm = true;
        StateHasChanged();
    }

    public void EditActivity(Activitys a)
    {
        activity = new Activitys
        {
            ActivityId = a.ActivityId,
            CustomerId = a.CustomerId,
            Date = a.Date,
            Note = a.Note
        };
        showForm = true;
        StateHasChanged();
    }

    public void HideForm()
    {
        showForm = false;
        activity = new Activitys();
        StateHasChanged();
    }

    private async Task LoadActivitiesAsync()
    {
        try
        {
            isLoading = true;
            StateHasChanged();

            Activities.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT activityid, customerid, date, note FROM activity ORDER BY date DESC",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Activities.Add(new Activitys
                {
                    ActivityId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    Date = reader.GetDateTime(2),
                    Note = reader.IsDBNull(3) ? "" : reader.GetString(3)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load activities", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private async Task LoadCustomersAsync()
    {
        try
        {
            Customers.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT customerid, name FROM customers ORDER BY name",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Customers.Add(new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load customers", ex.Message);
        }
    }

    public async Task SaveActivity()
    {
        // Validate required fields
        if (activity.CustomerId == 0)
        {
            await ShowWarningAlert("Validation Error", "Please select a customer!");
            return;
        }

        if (activity.Date == default)
        {
            await ShowWarningAlert("Validation Error", "Date is required!");
            return;
        }

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            if (activity.ActivityId == 0)
            {
                // Insert new activity
                cmd.CommandText = @"
                    INSERT INTO Activity(CustomerId, Date, Note)
                    VALUES (@customerId, @date, @note)";
            }
            else
            {
                // Update existing activity
                cmd.CommandText = @"
                    UPDATE Activity
                    SET CustomerId = @customerId, Date = @date, Note = @note
                    WHERE ActivityId = @id";
                cmd.Parameters.AddWithValue("id", activity.ActivityId);
            }

            cmd.Parameters.AddWithValue("customerId", activity.CustomerId);
            cmd.Parameters.AddWithValue("date", activity.Date);
            cmd.Parameters.AddWithValue("note", activity.Note ?? "");

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                string action = activity.ActivityId == 0 ? "added" : "updated";
                await ShowSuccessAlert("Success!", $"Activity {action} successfully!");
                
                HideForm();
                await LoadActivitiesAsync();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to save activity. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while saving: {ex.Message}");
        }
    }

    public async Task DeleteActivity(int id)
    {
        var activity = Activities.FirstOrDefault(a => a.ActivityId == id);
        if (activity == null) return;

        // Show confirmation dialog
        bool confirmed = await ShowConfirmationAlert(
            "Delete Activity",
            $"Are you sure you want to delete the activity from {activity.Date.ToString("yyyy-MM-dd HH:mm")}? This action cannot be undone!",
            "Yes, Delete",
            "Cancel"
        );

        if (!confirmed) return;

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Activity WHERE ActivityId = @id";
            cmd.Parameters.AddWithValue("id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Activities.RemoveAll(a => a.ActivityId == id);
                await ShowSuccessAlert("Deleted!", "Activity has been deleted successfully.");
                StateHasChanged();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to delete activity. Please try again.");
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

    #endregion
}