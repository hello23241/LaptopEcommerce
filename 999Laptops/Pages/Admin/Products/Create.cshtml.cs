using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Azure.Storage.Blobs;

namespace LaptopEcommerceAndMore.Pages.Admin.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly string _azureConnectionString;
        private readonly string _containerName = "product-images";

        public CreateModel(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _azureConnectionString = configuration["AzureStorage:ConnectionString"] ?? string.Empty;
        }

        [BindProperty]
        public LaptopEcommerceAndMore.Models.Products Product { get; set; }

        // CHANGED: Changed from IFormFile to List<IFormFile> to accept multiple files
        [BindProperty]
        public List<IFormFile> UploadedImages { get; set; }

        public SelectList BrandSelectList { get; set; }

        public async Task OnGetAsync()
        {
            var brands = await _context.Brands
                .OrderBy(b => b.BrandName)
                .ToListAsync();

            BrandSelectList = new SelectList(brands, "BrandId", "BrandName");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var brands = await _context.Brands
                    .OrderBy(b => b.BrandName)
                    .ToListAsync();
                BrandSelectList = new SelectList(brands, "BrandId", "BrandName");
                return Page();
            }

            // --- MULTIPLE AZURE BLOB STORAGE UPLOAD PROCESS ---
            if (UploadedImages != null && UploadedImages.Count > 0)
            {
                try
                {
                    BlobServiceClient blobServiceClient = new BlobServiceClient(_azureConnectionString);
                    BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
                    await containerClient.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.Blob);

                    string baseFileName = ConvertToSlug(Product.ProductName);
                    List<string> savedFileNames = new List<string>();

                    // Maintain a continuous variant counter across the loop evaluation
                    int counter = 1;

                    foreach (var image in UploadedImages)
                    {
                        if (image.Length == 0) continue;

                        string extension = Path.GetExtension(image.FileName).ToLower();
                        string finalFileName;
                        BlobClient blobClient;

                        // Continuous conflict checking loop
                        while (true)
                        {
                            finalFileName = counter == 1
                                ? $"{baseFileName}{extension}"
                                : $"{baseFileName}-{counter}{extension}";

                            blobClient = containerClient.GetBlobClient(finalFileName);

                            if (!await blobClient.ExistsAsync())
                            {
                                // Slot is safe to use, increment counter for the next image evaluation
                                counter++;
                                break;
                            }
                            counter++;
                        }

                        // Upload stream to Azure Storage
                        using (var stream = image.OpenReadStream())
                        {
                            await blobClient.UploadAsync(stream, true);
                        }

                        savedFileNames.Add(finalFileName);
                    }

                    // Join all saved filenames into a comma-separated string (e.g., "g14.png,g14-2.png")
                    if (savedFileNames.Count > 0)
                    {
                        Product.ProductImage = string.Join(",", savedFileNames);
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Azure Upload Error: {ex.Message}");

                    var brands = await _context.Brands.OrderBy(b => b.BrandName).ToListAsync();
                    BrandSelectList = new SelectList(brands, "BrandId", "BrandName");
                    return Page();
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(Product.ProductImage))
                {
                    Product.ProductImage = string.Empty;
                }
            }

            // Set system defaults
            Product.CreatedAt = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(Product.Status))
            {
                Product.Status = "Active";
            }
            if (string.IsNullOrWhiteSpace(Product.Description))
            {
                Product.Description = string.Empty;
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private string ConvertToSlug(string phrase)
        {
            if (string.IsNullOrEmpty(phrase)) return "product";

            string str = phrase.ToLower();
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = Regex.Replace(str, @"\s+", " ").Trim();
            str = str.Replace(" ", "-");

            return str;
        }
    }
}