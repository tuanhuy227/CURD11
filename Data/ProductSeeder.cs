using ProductApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductApi.Data
{
    public static class ProductSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Products.AnyAsync()) return;

            Console.WriteLine("Seeding 1,000,000 products...");

            const int total = 1_000_000;
            const int batchSize = 5_000;

            var rng = new Random(42);
            var categories = new[] { "Electronics", "Clothing", "Food", "Books", "Sports", "Toys", "Tools", "Beauty" };

            for (int i = 0; i < total; i += batchSize)
            {
                var batch = new List<Product>(batchSize);
                for (int j = 0; j < batchSize; j++)
                {
                    var id = i + j + 1;
                    batch.Add(new Product
                    {
                        Name = $"{categories[rng.Next(categories.Length)]} Product {id}",
                        Price = Math.Round((decimal)(rng.NextDouble() * 999 + 1), 2),
                        Stock = rng.Next(0, 1000)
                    });
                }

                await context.Products.AddRangeAsync(batch);
                await context.SaveChangesAsync();
                context.ChangeTracker.Clear();

                Console.WriteLine($"Seeded {Math.Min(i + batchSize, total):N0} / {total:N0}");
            }

            Console.WriteLine("Seeding completed!");
        }
    }
}
