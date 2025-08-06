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
    public class MappingRepository : IMappingRepository
    {
        private readonly AppDbContext _context;

        public MappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MappingEntity> AddMapping(MappingEntity mapping)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 1),
                new SqlParameter("@MappingId", mapping.MappingId),
                new SqlParameter("@SocietyId", mapping.SocietyId),
                new SqlParameter("@ProductId", mapping.ProductId),
                new SqlParameter("@StartDate", mapping.StartDate),
                new SqlParameter("@EndDate", mapping.EndDate),
                new SqlParameter("@MonthlyCostperflat", mapping.MonthlyCostperflat),
                new SqlParameter("@MonthlyCostpersociety", mapping.MonthlyCostpersociety)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC Sp_Mapping @Operation, @MappingId, @SocietyId, @ProductId, @StartDate, @EndDate, @MonthlyCostperflat, @MonthlyCostpersociety"
                , parameters);

            return mapping;
        }

        public async Task<IEnumerable<MappingEntity>> GetAllMapping()
        {
            var parameter = new SqlParameter("@Operation", 2); // GETALL operation

            return await _context.Mapping
                .FromSqlRaw("EXEC Sp_Mapping @Operation", parameter)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<MappingEntity> GetMappingById(Guid mappingId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation",3),
                new SqlParameter("@MappingId",mappingId)
            };

            var result = await _context.Mapping
                 .FromSqlRaw("EXEC Sp_Mapping @Operation, @MappingId", parameters)
                 .AsNoTracking()
                 .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<bool> UpdateMapping(Guid Id, MappingEntity mapping)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 4),
                new SqlParameter("@MappingId", mapping.MappingId),
                new SqlParameter("@SocietyId", mapping.SocietyId),
                new SqlParameter("@ProductId", mapping.ProductId),
                new SqlParameter("@StartDate", mapping.StartDate),
                new SqlParameter("@EndDate", mapping.EndDate),
                new SqlParameter("@MonthlyCostperflat", mapping.MonthlyCostperflat),
                new SqlParameter("@MonthlyCostpersociety", mapping.MonthlyCostpersociety)
            };

            var result = await _context.Database.ExecuteSqlRawAsync(
                "EXEC Sp_Mapping @Operation, @MappingId, @SocietyId, @Productid, @StartDate, @EndDate, @MonthlyCostperflat, @MonthlyCostpersociety"
                , parameters.ToArray());

            return result > 0;
        }

        public async Task<bool> DeleteMapping(Guid mappingId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation", 5), // DELETE operation
                new SqlParameter("@MappingId", mappingId) { SqlDbType = SqlDbType.UniqueIdentifier }
            };

            var result = await _context.Database.ExecuteSqlRawAsync(
            "EXEC Sp_Mapping @Operation, @MappingId",
            parameters);

            return result > 0;
        }
    }
}
