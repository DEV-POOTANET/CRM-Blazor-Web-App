using Microsoft.AspNetCore.Components;
using CRM.Model;
using Microsoft.JSInterop;
using Npgsql;

namespace CRM.Pages;

public class ProductBase : ComponentBase
{
    protected List<Product> Products { get; set; } = new();
    protected Product product = new Product();
    protected bool showForm = false;
    protected bool isLoading = false;

    [Inject]
    protected IJSRuntime JSRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await LoadProductsAsync();
    }

    public void NewProduct()
    {
        product = new Product();
        showForm = true;
        StateHasChanged();
    }

    public void EditProduct(Product p)
    {
        product = new Product
        {
            ProductId = p.ProductId,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            Description = p.Description
        };
        showForm = true;
        StateHasChanged();
    }

    public void HideForm()
    {
        showForm = false;
        product = new Product();
        StateHasChanged();
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            isLoading = true;
            StateHasChanged();

            Products.Clear();
            var db = new MyConnection();
            using var conn = db.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT productid, name, category, price, description FROM product ORDER BY productid",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Products.Add(new Product
                {
                    ProductId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    Description = reader.IsDBNull(4) ? "" : reader.GetString(4)
                });
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Failed to load products", ex.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    public async Task SaveProduct()
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            await ShowWarningAlert("Validation Error", "Product name is required!");
            return;
        }

        if (product.Price <= 0)
        {
            await ShowWarningAlert("Validation Error", "Price must be greater than zero!");
            return;
        }

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();

            if (product.ProductId == 0)
            {
                // Insert new product
                cmd.CommandText = @"
                    INSERT INTO Product(Name, Category, Price, Description)
                    VALUES (@name, @category, @price, @description)";
            }
            else
            {
                // Update existing product
                cmd.CommandText = @"
                    UPDATE Product
                    SET Name = @name, Category = @category, Price = @price, Description = @description
                    WHERE ProductId = @id";
                cmd.Parameters.AddWithValue("id", product.ProductId);
            }

            cmd.Parameters.AddWithValue("name", product.Name ?? "");
            cmd.Parameters.AddWithValue("category", product.Category ?? "");
            cmd.Parameters.AddWithValue("price", product.Price);
            cmd.Parameters.AddWithValue("description", product.Description ?? "");

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                string action = product.ProductId == 0 ? "added" : "updated";
                await ShowSuccessAlert("Success!", $"Product {action} successfully!");
                
                HideForm();
                await LoadProductsAsync();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to save product. Please try again.");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAlert("Database Error", $"An error occurred while saving: {ex.Message}");
        }
    }

    public async Task DeleteProduct(int id)
    {
        var product = Products.FirstOrDefault(p => p.ProductId == id);
        if (product == null) return;

        // Show confirmation dialog
        bool confirmed = await ShowConfirmationAlert(
            "Delete Product",
            $"Are you sure you want to delete '{product.Name}'? This action cannot be undone!",
            "Yes, Delete",
            "Cancel"
        );

        if (!confirmed) return;

        try
        {
            using var conn = new MyConnection().GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Product WHERE ProductId = @id";
            cmd.Parameters.AddWithValue("id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                Products.RemoveAll(p => p.ProductId == id);
                await ShowSuccessAlert("Deleted!", "Product has been deleted successfully.");
                StateHasChanged();
            }
            else
            {
                await ShowErrorAlert("Error", "Failed to delete product. Please try again.");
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