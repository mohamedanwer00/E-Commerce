using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Presistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Initialize()
        {
            try
            {
                var hasProducts = _dbContext.Products.Any();
                var hasBrands = _dbContext.ProductBrands.Any();
                var hasTypes = _dbContext.ProductTypes.Any();

                if(hasProducts&&hasProducts&&hasBrands)
                    return;
                if(!hasBrands)
                {
                }
                if(!hasTypes)
                {
                }
                if(!hasProducts)
                {
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework you prefer)
                Console.WriteLine($"An error occurred while initializing the database: {ex.Message}");
            }
        }

        private void SeedProductBrands<T,Tkey>(string fileName , DbSet<T> dbset)  where T : BaseEntity<Tkey>
        {
            var filePath=@"../ECommerce.Presistence/Data/DataSeed/SeedData/" + fileName;
        }
    }
}
