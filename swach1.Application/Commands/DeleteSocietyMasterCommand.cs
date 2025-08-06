using MediatR;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Commands
{
    public record DeleteSocietyMasterCommand(Guid Id):IRequest<bool>;
    public class DeleteSocietyMasterCommandHandler : IRequestHandler<DeleteSocietyMasterCommand, bool>
    {
        private readonly ISocietyMasterRepository _repository;

        public DeleteSocietyMasterCommandHandler(ISocietyMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteSocietyMasterCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteSocietyMasterAsync(request.Id);
        }
    }
}
