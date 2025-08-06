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
    public record GetAllMappingQuery : IRequest<IEnumerable<MappingEntity>>;
    public class GetAllMappingQueryHandler(IMappingRepository MappingRepository)
        : IRequestHandler<GetAllMappingQuery, IEnumerable<MappingEntity>>
    {
        public async Task<IEnumerable<MappingEntity>> Handle(GetAllMappingQuery request, CancellationToken cancellationToken)
        {
            return await MappingRepository.GetAllMapping();
        }
    }
}
