using swach1.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Interfaces
{
    public interface IProductMasterRepository
    {
        Task<ProductMasterEntity> AddProductMaster(ProductMasterEntity entity);
        Task<IEnumerable<ProductMasterEntity>> GetAllProductMaster();
        Task<ProductMasterEntity> GetProductMasterById(Guid id);
        Task<bool> UpdateProductMaster(Guid id, ProductMasterEntity entity);
        Task<bool> DeleteProductMaster(Guid id);
    }
}
