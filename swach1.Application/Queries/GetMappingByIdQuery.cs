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
    public record GetMappingByIdQuery(Guid MappingId)
        : IRequest<MappingEntity?>;

    public class GetMappingByIdQueryHandler
        : IRequestHandler<GetMappingByIdQuery, MappingEntity?>
    {
        private readonly IMappingRepository _repository;

        public GetMappingByIdQueryHandler(IMappingRepository repository)
        {
            _repository = repository;
        }

        public async Task<MappingEntity> Handle(GetMappingByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetMappingById(request.MappingId);
        }
    }
}
