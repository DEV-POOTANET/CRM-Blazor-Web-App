using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;

namespace CRM.Pages;

public class OpportunityBase : ComponentBase
{
    protected List<Opportunity> Opportunities { get; set; } = new();
    protected List<Customer> Customers { get; set; } = new();
    protected List<Product> Products { get; set; } = new();
    protected Opportunity opportunity = new Opportunity();
    protected bool showForm = false;
    protected bool isLoading = false;

    [Inject]
    protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await Task.WhenAll(LoadCustomersAsync(), LoadProductsAsync(), LoadOpportunitiesAsync());
    }

    public void NewOpportunity()
    {
        opportunity = new Opportunity();
        showForm = true;
        StateHasChanged();
    }

    public void EditOpportunity(Opportunity o)
    {
        opportunity = new Opportunity
        {
            OpportunityId = o.OpportunityId,
            CustomerId = o.CustomerId,
            ProductId = o.ProductId,
            Name = o.Name,
            Value = o.Value,
            ExpectedCloseDate = o.ExpectedCloseDate,
            Status = o.Status,
            Note = o.Note
        };
        showForm = true;
        StateHasChanged();
    }

    public void HideForm()
    {
        showForm = false;
        opportunity = new Opportunity();
        StateHasChanged();
    }

    private async Task LoadOpportunitiesAsync()
    {
        try
        {
            isLoading = true;
            StateHasChanged();

            Opportunities.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT opportunityid, customerid, productid, name, value, expectedclosedate, status, note " +
                "FROM opportunity ORDER BY opportunityid",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Opportunities.Add(new Opportunity
                {
                    OpportunityId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    ProductId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Name = reader.GetString(3),
                    Value = reader.GetDecimal(4),
                    ExpectedCloseDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    Status = reader.GetString(6),
                    Note = reader.IsDBNull(7) ? "" : reader.GetString(7)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load opportunities", ex.Message);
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

    private async Task LoadProductsAsync()
    {
        try
        {
            Products.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT productid, name FROM product ORDER BY name",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Products.Add(new Product
                {
                    ProductId = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load products", ex.Message);
        }
    }

    public async Task SaveOpportunity()
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(opportunity.Name))
        {
            await ShowWarningAlert("Validation Error", "Opportunity name is required!");
            return;
        }

        if (opportunity.CustomerId == 0)
        {
            await ShowWarningAlert("Validation Error", "Please select a customer!");
            return;
        }

        if (opportunity.ProductId == 0)
        {
            await ShowWarningAlert("Validation Error", "Please select a product!");
            return;
        }

        if (opportunity.Value <= 0)
        {
            await ShowWarningAlert("Validation Error", "Value must be greater than zero!");
            return;
        }

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            if (opportunity.OpportunityId == 0)
            {
                // Insert new opportunity
                cmd.CommandText = @"
                    INSERT INTO Opportunity(CustomerId, ProductId, Name, Value, ExpectedCloseDate, Status, Note)
                    VALUES (@customerId, @productId, @name, @value, @expectedCloseDate, @status, @note)";
            }
            else
            {
                // Update existing opportunity
                cmd.CommandText = @"
                    UPDATE Opportunity
                    SET CustomerId = @customerId, ProductId = @productId, Name = @name, Value = @value,
                        ExpectedCloseDate = @expectedCloseDate, Status = @status, Note = @note
                    WHERE OpportunityId = @id";
                cmd.Parameters.AddWithValue("id", opportunity.OpportunityId);
            }

            cmd.Parameters.AddWithValue("customerId", opportunity.CustomerId);
            cmd.Parameters.AddWithValue("productId", opportunity.ProductId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("name", opportunity.Name ?? "");
            cmd.Parameters.AddWithValue("value", opportunity.Value);
            cmd.Parameters.AddWithValue("expectedCloseDate", opportunity.ExpectedCloseDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("status", opportunity.Status ?? "New");
            cmd.Parameters.AddWithValue("note", opportunity.Note ?? "");

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                string action = opportunity.OpportunityId == 0 ? "added" : "updated";
                await ShowSuccessAlert("Success!", $"Opportunity {action} successfully!");
                
                HideForm();
                await LoadOpportunitiesAsync();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to save opportunity. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while saving: {ex.Message}");
        }
    }

    public async Task DeleteOpportunity(int id)
    {
        var opportunity = Opportunities.FirstOrDefault(o => o.OpportunityId == id);
        if (opportunity == null) return;

        // Show confirmation dialog
        bool confirmed = await ShowConfirmationAlert(
            "Delete Opportunity",
            $"Are you sure you want to delete '{opportunity.Name}'? This action cannot be undone!",
            "Yes, Delete",
            "Cancel"
        );

        if (!confirmed) return;

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Opportunity WHERE OpportunityId = @id";
            cmd.Parameters.AddWithValue("id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Opportunities.RemoveAll(o => o.OpportunityId == id);
                await ShowSuccessAlert("Deleted!", "Opportunity has been deleted successfully.");
                StateHasChanged();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to delete opportunity. Please try again.");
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