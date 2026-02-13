
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Persistence.Data.DataSeeding;

public class DataInitializer : IDataInitializer
{
    private readonly StoreDbContext _dbContext;

    public DataInitializer(StoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var hasProducts =await _dbContext.Products.AnyAsync();
            var hasBrands =await _dbContext.ProductBrands.AnyAsync();
            var hasTypes =await _dbContext.ProductTypes.AnyAsync();
            if (hasProducts && hasBrands && hasTypes) return;
            if (!hasBrands)

               await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);

            if (!hasTypes)

              await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
              await _dbContext.SaveChangesAsync();

            if (!hasProducts)

               await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);


           await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Data Seeding Failed : {ex}");
        }
    }
    private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbSet) where T : BaseEntity<TKey>
    {
        var filePath = @"..\E Commerce.Persistence\Data\DataSeeding\JSONData\" + fileName;
        if (!File.Exists(filePath)) throw new FileNotFoundException($"File {filePath} is not Exists");

        try
        {
            using var dataStream = File.OpenRead(filePath);
            var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream);
            if (data is not null)
            {
              await  dbSet.AddRangeAsync(data);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error occurred while seeding data from {fileName}: {ex.Message}", ex);
        }
    }
}
