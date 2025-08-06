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
    public record AddMappingCommand(
        string SocietyId,
        string ProductId,
        int StartDate,
        int EndDate,       
        int MonthlyCostperflat,
        int MonthlyCostpersociety
        ) : IRequest<MappingEntity>;
    public class AddMappingCommandHandler : IRequestHandler<AddMappingCommand, MappingEntity>
    {
        private readonly IMappingRepository _repository;

        public AddMappingCommandHandler(IMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<MappingEntity> Handle(AddMappingCommand request, CancellationToken cancellationToken)
        {
            var mapping = new MappingEntity
            {
                MappingId = Guid.NewGuid(),
                SocietyId = request.SocietyId,
                ProductId = request.ProductId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                MonthlyCostperflat = request.MonthlyCostperflat,
                MonthlyCostpersociety = request.MonthlyCostpersociety,
            };

            return await _repository.AddMapping(mapping);
        }
    }
}
