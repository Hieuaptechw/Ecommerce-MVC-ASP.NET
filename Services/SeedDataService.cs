using Ecommerce.Models;
using Ecommerce.Services;
using Microsoft.Extensions.Options;

namespace Ecommerce.Services
{
    public class SeedDataService
    {
        private readonly MongoDBService _mongoDBService;

        public SeedDataService(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task InitializeDataAsync()
        {
       
            var existingCategories = await _mongoDBService.GetCategoriesAsync();
            if (existingCategories.Any()) return;

            var categories = new List<Category>
            {
                new Category { CategoryId = 1, Name = "Điện thoại", Description = "Các loại điện thoại thông minh" },
                new Category { CategoryId = 2, Name = "Laptop", Description = "Máy tính xách tay các loại" },
                new Category { CategoryId = 3, Name = "Tablet", Description = "Máy tính bảng hiện đại" },
                new Category { CategoryId = 4, Name = "Phụ kiện", Description = "Phụ kiện công nghệ" },
                new Category { CategoryId = 5, Name = "Smartwatch", Description = "Đồng hồ thông minh" },
                new Category { CategoryId = 6, Name = "Âm thanh", Description = "Tai nghe, loa bluetooth" }
            };

            foreach (var category in categories)
            {
                await _mongoDBService.CreateCategoryAsync(category);
            }

            var products = new List<Product>
            {
                new Product { ProductId = 1, Name = "iPhone 14 Pro", Description = "iPhone 14 Pro 128GB", Price = 26990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=iPhone+14+Pro", CategoryId = 1 },
                new Product { ProductId = 2, Name = "Samsung Galaxy S23", Description = "Samsung Galaxy S23 Ultra", Price = 23990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Galaxy+S23", CategoryId = 1 },
                new Product { ProductId = 3, Name = "MacBook Pro M2", Description = "MacBook Pro 14 inch M2", Price = 42990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=MacBook+Pro", CategoryId = 2 },
                new Product { ProductId = 4, Name = "Dell XPS 13", Description = "Dell XPS 13 2023", Price = 32990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Dell+XPS+13", CategoryId = 2 },
                new Product { ProductId = 5, Name = "iPad Pro 12.9", Description = "iPad Pro 12.9 inch M2", Price = 31990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=iPad+Pro", CategoryId = 3 },
                new Product { ProductId = 6, Name = "Samsung Galaxy Tab S9", Description = "Máy tính bảng Samsung Tab S9", Price = 19990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Galaxy+Tab+S9", CategoryId = 3 },
                new Product { ProductId = 7, Name = "Tai nghe AirPods Pro", Description = "Tai nghe không dây AirPods Pro", Price = 5990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=AirPods+Pro", CategoryId = 4 },
                new Product { ProductId = 8, Name = "Chuột Logitech MX Master 3", Description = "Chuột không dây cao cấp", Price = 2990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Logitech+MX+3", CategoryId = 4 },
                new Product { ProductId = 9, Name = "Apple Watch Series 8", Description = "Apple Watch Series 8 GPS 41mm", Price = 11990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Apple+Watch+8", CategoryId = 5 },
                new Product { ProductId = 10, Name = "Samsung Galaxy Watch 5", Description = "Đồng hồ Galaxy Watch 5", Price = 8990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Galaxy+Watch+5", CategoryId = 5 },
                new Product { ProductId = 11, Name = "Loa JBL Charge 5", Description = "Loa bluetooth JBL Charge 5", Price = 4990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=JBL+Charge+5", CategoryId = 6 },
                new Product { ProductId = 12, Name = "Tai nghe Sony WH-1000XM5", Description = "Tai nghe chống ồn Sony cao cấp", Price = 8990000, ImageUrl = "https://placehold.co/300x400/7c3aed/ffffff?text=Sony+WH-1000XM5", CategoryId = 6 }
            };

            foreach (var product in products)
            {
                await _mongoDBService.CreateProductAsync(product);
            }
        }
    }
}