using MediatR;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Commands
{
    public record DeleteProductMasterCommand(Guid Id) :IRequest<bool>;
    public class DeleteProductMasterCommandHandler : IRequestHandler<DeleteProductMasterCommand, bool>
    {
        private readonly IProductMasterRepository _repository;

        public DeleteProductMasterCommandHandler(IProductMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteProductMasterCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteProductMaster(request.Id);
        }
    }
}
