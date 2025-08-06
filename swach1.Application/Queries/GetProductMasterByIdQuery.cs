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
    public record GetProductMasterByIdQuery(Guid ProductId)
        : IRequest<ProductMasterEntity?>;

    public class GetProductMasterByIdQueryHandler
        : IRequestHandler<GetProductMasterByIdQuery, ProductMasterEntity?>
    {
        private readonly IProductMasterRepository _repository;

        public GetProductMasterByIdQueryHandler(IProductMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductMasterEntity> Handle(GetProductMasterByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetProductMasterById(request.ProductId);
        }
    }
}
