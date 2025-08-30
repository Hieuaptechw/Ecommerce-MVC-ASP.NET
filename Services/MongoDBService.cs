using Ecommerce.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Ecommerce.Services
{
    public class MongoDBService
    {
        private readonly IMongoDatabase _database;

        public MongoDBService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var client = new MongoClient(mongoDBSettings.Value.ConnectionString);
            _database = client.GetDatabase(mongoDBSettings.Value.DatabaseName);
        }

        public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Categories");
        public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await Categories.Find(_ => true).ToListAsync();
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await Products.Find(_ => true).ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(string id)
        {
            return await Products.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await Products.Find(p => p.CategoryId == categoryId).ToListAsync();
        }

        public async Task CreateCategoryAsync(Category category)
        {
            await Categories.InsertOneAsync(category);
        }

        public async Task CreateProductAsync(Product product)
        {
            await Products.InsertOneAsync(product);
        }
    }
}
