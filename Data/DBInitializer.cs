using ProductCatalog.Data;
using ProductCatalog.Models;

namespace ProductsCatalog.Data
{
    public class DBInitializer
    {
        public static void Seed(AppDBContext context)
        {
            // Ensure DB is created
            context.Database.EnsureCreated();

            // If data already exists → skip
            if (context.Products.Any())
                return;

            var products = new List<Product>
        {
            new Product
            {
                ProductName = "Laptop",
                PricePerItem = 1200,
                AverageCustomerRating = 4.5
            },
            new Product
            {
                ProductName = "Mobile",
                PricePerItem = 800,
                AverageCustomerRating = 4.8
            }
        };

            context.Products.AddRange(products);
            context.SaveChanges();

            var attributes = new List<ProductAttribute>
        {
            new ProductAttribute { ProductId = 1, AttributeName = "Color", AttributeValue = "Silver" },
            new ProductAttribute { ProductId = 1, AttributeName = "RAM", AttributeValue = "16GB" },
            new ProductAttribute { ProductId = 2, AttributeName = "Color", AttributeValue = "Black" }
        };

            context.ProductAttributes.AddRange(attributes);
            context.SaveChanges();
        }
    }
}
