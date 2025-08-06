using MediatR;
using swach1.Core.Entities;
using swach1.Core.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Commands
{
    public record AddProductMasterCommand(
        string ProductName,
        string ShortName,
        int     MonthlyCostperflat,
        int MonthlyCostpersociety
        ) : IRequest< ProductMasterEntity>;
    public class AddProductMasterCommandHandler : IRequestHandler<AddProductMasterCommand, ProductMasterEntity>
    {
        private readonly IProductMasterRepository _repository;

        public AddProductMasterCommandHandler(IProductMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductMasterEntity> Handle(AddProductMasterCommand request,CancellationToken cancellationToken)
        {
            var product = new ProductMasterEntity
            {
                ProductId = Guid.NewGuid(),
                ProductName = request.ProductName,
                ShortName = request.ShortName,
                MonthlyCostperflat = request.MonthlyCostperflat,
                MonthlyCostpersociety = request.MonthlyCostpersociety,
            };

            return await _repository.AddProductMaster(product);
        }
    }
}
