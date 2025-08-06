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
    public record UpdateProductMasterCommand(
            Guid ProductId,
            string ProductName,
            string ShortName,
            int    MonthlyCostperflat,            
            int MonthlyCostpersociety            
        ) : IRequest<bool>;

    public class UpdateProductMasterCommandHandler : IRequestHandler<UpdateProductMasterCommand, bool>
    {
        private readonly IProductMasterRepository _repository;

        public UpdateProductMasterCommandHandler(IProductMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateProductMasterCommand request, CancellationToken cancellationToken)
        {
            var Product = new ProductMasterEntity
            {
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                ShortName = request.ShortName,
                MonthlyCostperflat = request.MonthlyCostperflat,
                MonthlyCostpersociety = request.MonthlyCostpersociety
            };

            return await _repository.UpdateProductMaster(request.ProductId, Product);
        }
    }
}
