using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;

namespace CRM.Pages;

public class DashboardBase : ComponentBase
{
    protected int CustomerCount { get; set; }
    protected int ProductCount { get; set; }
    protected int OpportunityCount { get; set; }
    protected int ActivityCount { get; set; }
    protected Dictionary<string, int> OpportunityStatusCounts { get; set; } = new Dictionary<string, int>
    {
        { "New", 0 },
        { "In Progress", 0 },
        { "Won", 0 },
        { "Lost", 0 }
    };
    protected List<Activitys> RecentActivities { get; set; } = new();
    protected List<Opportunity> TopOpportunities { get; set; } = new();
    protected List<Customer> Customers { get; set; } = new();
    protected List<Product> Products { get; set; } = new();
    protected bool isLoading = true;

    [Inject]
    protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            isLoading = true;
            await Task.WhenAll(
                LoadCountsAsync(),
                LoadOpportunityStatusCountsAsync(),
                LoadRecentActivitiesAsync(),
                LoadTopOpportunitiesAsync(),
                LoadCustomersAsync(),
                LoadProductsAsync()
            );
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load dashboard", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private async Task LoadCountsAsync()
    {
        try
        {
            var db = new MyConnection();
            using var conn = db.GetConnection();

            // Customer count
            using var customerCmd = new NpgsqlCommand("SELECT COUNT(*) FROM customers", conn);
            CustomerCount = Convert.ToInt32(await customerCmd.ExecuteScalarAsync());

            // Product count
            using var productCmd = new NpgsqlCommand("SELECT COUNT(*) FROM product", conn);
            ProductCount = Convert.ToInt32(await productCmd.ExecuteScalarAsync());

            // Opportunity count
            using var opportunityCmd = new NpgsqlCommand("SELECT COUNT(*) FROM opportunity", conn);
            OpportunityCount = Convert.ToInt32(await opportunityCmd.ExecuteScalarAsync());

            // Activity count
            using var activityCmd = new NpgsqlCommand("SELECT COUNT(*) FROM activity", conn);
            ActivityCount = Convert.ToInt32(await activityCmd.ExecuteScalarAsync());
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"Failed to load counts: {ex.Message}");
        }
    }

    private async Task LoadOpportunityStatusCountsAsync()
    {
        try
        {
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT status, COUNT(*) FROM opportunity GROUP BY status",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var status = reader.GetString(0);
                var count = reader.GetInt32(1);
                if (OpportunityStatusCounts.ContainsKey(status))
                {
                    OpportunityStatusCounts[status] = count;
                }
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"Failed to load opportunity status counts: {ex.Message}");
        }
    }

    private async Task LoadRecentActivitiesAsync()
    {
        try
        {
            RecentActivities.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT activityid, customerid, date, note FROM activity ORDER BY date DESC LIMIT 5",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                RecentActivities.Add(new Activitys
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
            await ShowErrorAlert("Database Error", $"Failed to load recent activities: {ex.Message}");
        }
    }

    private async Task LoadTopOpportunitiesAsync()
    {
        try
        {
            TopOpportunities.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT opportunityid, customerid, productid, name, value, status " +
                "FROM opportunity ORDER BY value DESC LIMIT 5",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                TopOpportunities.Add(new Opportunity
                {
                    OpportunityId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    ProductId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Name = reader.GetString(3),
                    Value = reader.GetDecimal(4),
                    Status = reader.GetString(5)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"Failed to load top opportunities: {ex.Message}");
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
            await ShowErrorAlert("Database Error", $"Failed to load customers: {ex.Message}");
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
            await ShowErrorAlert("Database Error", $"Failed to load products: {ex.Message}");
        }
    }

    #region SweetAlert Methods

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

    #endregion
}