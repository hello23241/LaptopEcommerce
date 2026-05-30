using LaptopEcommerceAndMore.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LaptopEcommerceAndMore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context, IWebHostEnvironment env)
        {
            // Apply migrations and ensure database exists
            context.Database.Migrate();

            // Exit if data already exists
            if (context.Products.Any()) return;

            // Directory where images are stored
            var webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
                ? Path.Combine(AppContext.BaseDirectory, "wwwroot")
                : env.WebRootPath;

            var imgDir = Path.Combine(webRoot, "img");
            var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

            var imageFiles = Directory.Exists(imgDir)
                ? Directory.GetFiles(imgDir)
                    .Where(f => allowedExts.Contains(Path.GetExtension(f).ToLowerInvariant()))
                    .Select(Path.GetFileName)
                    .Where(f => !string.IsNullOrWhiteSpace(f))
                    .ToList()
                : new List<string>();

            Console.WriteLine($"SEED: Image directory = {imgDir}");
            Console.WriteLine($"SEED: Found {imageFiles.Count} supported image file(s).");

            // Prepare dictionaries from existing data (idempotent seeding)
            var brandsDict = context.Brands
                .AsNoTracking()
                .ToDictionary(b => b.BrandName, b => b.BrandId, StringComparer.OrdinalIgnoreCase);

            var categoriesDict = context.Categories
                .AsNoTracking()
                .ToDictionary(c => c.Slug, c => c.CategoryId, StringComparer.OrdinalIgnoreCase);

            // Ensure base categories
            if (!categoriesDict.ContainsKey("laptops"))
            {
                var catLaptop = new Categories
                {
                    CategoryName = "Laptops",
                    Slug = "laptops",
                    Icon = "fa-laptop",
                    Description = "All laptop products"
                };
                context.Categories.Add(catLaptop);
                context.SaveChanges();
                categoriesDict[catLaptop.Slug] = catLaptop.CategoryId;
            }

            if (!categoriesDict.ContainsKey("accessories"))
            {
                var catAccessory = new Categories
                {
                    CategoryName = "Accessories",
                    Slug = "accessories",
                    Icon = "fa-mouse",
                    Description = "Accessories and peripherals"
                };
                context.Categories.Add(catAccessory);
                context.SaveChanges();
                categoriesDict[catAccessory.Slug] = catAccessory.CategoryId;
            }

            // Helper functions
            string ToTitle(string s) => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s?.Replace('-', ' ').Replace('_', ' ').Trim() ?? "");

            var rnd = new Random();

            foreach (var img in imageFiles)
            {
                var name = Path.GetFileNameWithoutExtension(img);
                if (string.IsNullOrWhiteSpace(name)) continue;

                // Split by delimiters
                var tokens = name.Split(new[] { '-', '_', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(t => t.Trim())
                                 .ToArray();
                if (tokens.Length == 0) continue;

                // Heuristic: first token = brand, rest = model
                var brandToken = ToTitle(tokens[0]);
                var modelToken = tokens.Length > 1 ? ToTitle(string.Join(' ', tokens.Skip(1))) : ToTitle(tokens[0]);

                // Determine category
                var lower = name.ToLowerInvariant();
                string categorySlug = "laptops";
                if (lower.Contains("gaming") || lower.Contains("gamer")) categorySlug = "gaming-laptops";
                else if (lower.Contains("office") || lower.Contains("xps") || lower.Contains("macbook") || lower.Contains("pro")) categorySlug = "office-laptops";
                else if (lower.Contains("mouse") || lower.Contains("keyboard") || lower.Contains("headset") || lower.Contains("logitech")) categorySlug = "accessories";

                // Ensure category exists
                if (!categoriesDict.TryGetValue(categorySlug, out var categoryId))
                {
                    var category = new Categories
                    {
                        CategoryName = ToTitle(categorySlug.Replace('-', ' ')),
                        Slug = categorySlug,
                        Icon = "fa-folder",
                        Description = "Auto-generated category"
                    };
                    context.Categories.Add(category);
                    context.SaveChanges();
                    categoryId = category.CategoryId;
                    categoriesDict[categorySlug] = categoryId;
                }

                // Ensure brand exists
                if (!brandsDict.TryGetValue(brandToken, out var brandId))
                {
                    var brand = new Brands
                    {
                        BrandName = brandToken,
                        BrandLogo = string.Empty,
                        ContactInfo = string.Empty,
                        Address = string.Empty
                    };
                    context.Brands.Add(brand);
                    context.SaveChanges();
                    brandId = brand.BrandId;
                    brandsDict[brandToken] = brandId;
                }

                // Avoid duplicate products by image file name
                if (context.Products.Any(p => p.ProductImage == img))
                {
                    continue;
                }

                // Create product
                var product = new Products
                {
                    ProductName = string.IsNullOrWhiteSpace(modelToken) ? brandToken : modelToken,
                    BrandID = brandId,
                    CategoryID = categoryId,
                    BasePrice = Math.Round((decimal)(rnd.NextDouble() * 1800 + 100), 2),
                    StockQuantity = rnd.Next(5, 100),
                    ProductImage = img,
                    Status = "Available",
                    Description = "Auto-generated from image: " + img
                };

                context.Products.Add(product);
                context.SaveChanges();

                // Optionally add simple ProductDetails placeholder
                var details = new ProductDetails
                {
                    Product = product,
                    CPU = "TBD",
                    RAM = "TBD",
                    GPU = "TBD",
                    Display = "TBD",
                    Storage = "TBD",
                    Battery = "TBD",
                    Weight = "TBD",
                    OS = "TBD",
                    Extra = "Generated from images"
                };
                context.ProductDetails.Add(details);
                context.SaveChanges();
            }

            Console.WriteLine($"SEED: Completed. Inserted {context.Products.Count()} product(s).");
        }
    }
}
