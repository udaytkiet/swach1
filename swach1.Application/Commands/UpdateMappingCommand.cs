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
    public record UpdateMappingCommand(
            Guid MappingId,
            string SocietyId,
            string ProductId,
            int StartDate,
            int EndDate,
            int MonthlyCostperflat,
            int MonthlyCostpersociety
        ) : IRequest<bool>;

    public class UpdateMappingCommandHandler : IRequestHandler<UpdateMappingCommand, bool>
    {
        private readonly IMappingRepository _repository;

        public UpdateMappingCommandHandler(IMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateMappingCommand request, CancellationToken cancellationToken)
        {
            var mapping = new MappingEntity
            {
                MappingId = request.MappingId,
                SocietyId = request.SocietyId,
                ProductId = request.ProductId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                MonthlyCostperflat = request.MonthlyCostperflat,
                MonthlyCostpersociety = request.MonthlyCostpersociety,
            };

            return await _repository.UpdateMapping(request.MappingId, mapping);
        }
    }
}
