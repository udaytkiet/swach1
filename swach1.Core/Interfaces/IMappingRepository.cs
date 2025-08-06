using swach1.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Interfaces
{
    public interface IMappingRepository
    {
        Task<MappingEntity> AddMapping(MappingEntity entity);
        Task<IEnumerable<MappingEntity>> GetAllMapping();
        Task<MappingEntity> GetMappingById(Guid id);
        Task<bool> UpdateMapping(Guid id, MappingEntity entity);
        Task<bool> DeleteMapping(Guid id);
    }
}
