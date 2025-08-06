using MediatR;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Commands
{
    public record DeleteMappingCommand(Guid Id) : IRequest<bool>;
    public class DeleteMappingCommandHandler : IRequestHandler<DeleteMappingCommand, bool>
    {
        private readonly IMappingRepository _repository;

        public DeleteMappingCommandHandler(IMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteMappingCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteMapping(request.Id);
        }
    }
}
