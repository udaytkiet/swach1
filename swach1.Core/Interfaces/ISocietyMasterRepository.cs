using swach1.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Interfaces
{
    public interface ISocietyMasterRepository
    {
        Task<SocietyMasterEntity> AddSocietyMasterAsync(SocietyMasterEntity entity);
        Task<IEnumerable<SocietyMasterEntity>> GetAllSocietyMaster();
        Task<SocietyMasterEntity> GetSocietyMasterById(Guid id);        
        Task<bool> UpdateSocietyMaster(Guid Id, SocietyMasterEntity entity);
        Task<bool> DeleteSocietyMasterAsync(Guid Id);        
    }
}
