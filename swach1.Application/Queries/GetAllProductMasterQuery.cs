using MediatR;
using swach1.Core.Entities;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Queries
{
    public record GetAllProductMasterQuery : IRequest<IEnumerable<ProductMasterEntity>>;
    public class GetAllProductMasterQueryHandler(IProductMasterRepository ProductMasterRepository)
        : IRequestHandler<GetAllProductMasterQuery, IEnumerable<ProductMasterEntity>>
    {
        public async Task<IEnumerable<ProductMasterEntity>> Handle(GetAllProductMasterQuery request, CancellationToken cancellationToken)
        {
            return await ProductMasterRepository.GetAllProductMaster();
        }
    }
}
