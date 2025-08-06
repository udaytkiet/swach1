// Infrastructure/Data/Repositories/SocietyRepository.cs
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using swach1.Core.Entities;
using swach1.Core.Interfaces;
using swach1.Infrastructure.Repositories;
using System.Data;

namespace swach1.Infrastructure.Data.Repositories
{
    public class SocietyRepository : ISocietyMasterRepository
    {
        private readonly AppDbContext _context;

        public SocietyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SocietyMasterEntity> AddSocietyMasterAsync(SocietyMasterEntity society)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 1), // CREATE operation
                new SqlParameter("@SocietyId", society.SocietyId) { SqlDbType = SqlDbType.UniqueIdentifier },
                new SqlParameter("@SocietyName", society.SocietyName),
                new SqlParameter("@Address1", society.Address1),
                new SqlParameter("@PinCode", society.PinCode),
                new SqlParameter("@PersonName", society.PersonName),
                new SqlParameter("@MobileNo", society.MobileNo),
                new SqlParameter("@LandlineNo", society.LandlineNo),
                new SqlParameter("@EmailId", society.EmailId),
                new SqlParameter("@NoofFlats", society.NoofFlats),
                new SqlParameter("@TypeofFlat", society.TypeofFlat)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC Sp_SocietyMaster @Operation, @SocietyId, @SocietyName, @Address1, @PinCode, " +
                "@PersonName, @MobileNo, @LandlineNo, @EmailId, @NoofFlats, @TypeofFlat",
                parameters);

            return society;
        }

        public async Task<IEnumerable<SocietyMasterEntity>> GetAllSocietyMaster()
        {
            var parameter = new SqlParameter("@Operation", 2); // GETALL operation

            return await _context.SocietyMaster
                .FromSqlRaw("EXEC Sp_SocietyMaster @Operation", parameter)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<SocietyMasterEntity?> GetSocietyMasterById(Guid societyId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation", 3), // GETBYID operation
                new SqlParameter("@SocietyId", societyId)
            };

            var result = await _context.SocietyMaster
                .FromSqlRaw("EXEC Sp_SocietyMaster @Operation, @SocietyId", parameters)
                .AsNoTracking()
                .ToListAsync();

            return result.FirstOrDefault();
        }
        
        public async Task<bool> UpdateSocietyMaster(Guid Id, SocietyMasterEntity society)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Operation", 4), // Update operation
                new SqlParameter("@SocietyId", society.SocietyId),
                new SqlParameter("@SocietyName", society.SocietyName),
                new SqlParameter("@Address1", society.Address1),
                new SqlParameter("@PinCode", society.PinCode),
                new SqlParameter("@PersonName", society.PersonName),
                new SqlParameter("@MobileNo", society.MobileNo),
                new SqlParameter("@LandlineNo", string.IsNullOrEmpty(society.LandlineNo) ? DBNull.Value : (object)society.LandlineNo),
                new SqlParameter("@EmailId", society.EmailId),
                new SqlParameter("@NoofFlats", society.NoofFlats),
                new SqlParameter("@TypeofFlat", society.TypeofFlat)
            };

            var result = await _context.Database.ExecuteSqlRawAsync(
            "EXEC Sp_SocietyMaster @Operation, @SocietyId, @SocietyName, @Address1, @PinCode, " +
            "@PersonName, @MobileNo, @LandlineNo, @EmailId, @NoofFlats, @TypeofFlat",
            parameters.ToArray());

            return result > 0;
        }

        public async Task<bool> DeleteSocietyMasterAsync(Guid societyId)
        {
            var parameters = new[]
            {
                new SqlParameter("@Operation", 5), // DELETE operation
                new SqlParameter("@SocietyId", societyId) { SqlDbType = SqlDbType.UniqueIdentifier }
            };

            var result = await _context.Database.ExecuteSqlRawAsync(
            "EXEC Sp_SocietyMaster @Operation, @SocietyId",
            parameters);

            return result > 0;
        }
    }
}