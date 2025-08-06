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
    public record GetAllSocietyMasterQuery : IRequest<IEnumerable<SocietyMasterEntity>>;
    public class GetAllSocietyMasterQueryHandler(ISocietyMasterRepository societyMasterRepository)
        : IRequestHandler<GetAllSocietyMasterQuery,IEnumerable<SocietyMasterEntity>>
    {
        public async Task<IEnumerable<SocietyMasterEntity>>Handle(GetAllSocietyMasterQuery request, CancellationToken cancellationToken)
        {
            return await societyMasterRepository.GetAllSocietyMaster();
        }
    }
}
