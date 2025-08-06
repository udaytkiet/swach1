using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using swach1.Core.Entities;
using swach1.Core.Interfaces;
using swach1.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Infrastructure.Repositories
{
    public class ProductRepository : IProductMasterRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductMasterEntity> AddProductMaster(ProductMasterEntity product)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 1),
                new SqlParameter("@ProductId", product.ProductId) { SqlDbType = SqlDbType.UniqueIdentifier },
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@ShortName", product.ShortName),
                new SqlParameter("@MonthlyCostperflat", product.MonthlyCostperflat),
                new SqlParameter("@MonthlyCostpersociety", product.MonthlyCostpersociety)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC Sp_ProductMaster @Operation, @Productid, @ProductName, @ShortName, @MonthlyCostperflat, @MonthlyCostpersociety"
                , parameters);

            return product;
        }

        public async Task<IEnumerable<ProductMasterEntity>> GetAllProductMaster()
        {
            var parameter = new SqlParameter("@Operation", 2); // GETALL operation

            return await _context.ProductMaster
                .FromSqlRaw("EXEC Sp_ProductMaster @Operation", parameter)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProductMasterEntity> GetProductMasterById(Guid productId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation",3),
                new SqlParameter("@Productid",productId)
            };

           var result= await _context.ProductMaster
                .FromSqlRaw("EXEC Sp_ProductMaster @Operation, @Productid",parameters)
                .AsNoTracking()
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateProductMaster(Guid Id, ProductMasterEntity product)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 4),
                new SqlParameter("@ProductId", product.ProductId),
                new SqlParameter("@ProductName", product.ProductName),
                new SqlParameter("@ShortName", product.ShortName),
                new SqlParameter("@MonthlyCostperflat", product.MonthlyCostperflat),
                new SqlParameter("@MonthlyCostpersociety", product.MonthlyCostpersociety)
            };

            var result =await _context.Database.ExecuteSqlRawAsync(
                "EXEC Sp_ProductMaster @Operation, @Productid, @ProductName, @ShortName, @MonthlyCostperflat, @MonthlyCostpersociety"
                , parameters.ToArray());

            return result >0;
        }

        public async Task<bool> DeleteProductMaster(Guid productId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation", 5), // DELETE operation
                new SqlParameter("@ProductId", productId) { SqlDbType = SqlDbType.UniqueIdentifier }
            };

            var result = await _context.Database.ExecuteSqlRawAsync(
            "EXEC Sp_ProductMaster @Operation, @ProductId",
            parameters);

            return result > 0;
        }
    }
}
