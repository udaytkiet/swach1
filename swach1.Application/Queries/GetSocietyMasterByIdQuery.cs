using MediatR;
using swach1.Core.Entities;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Queries
{
    public record GetSocietyMasterByIdQuery(Guid SocietyId)
        : IRequest<SocietyMasterEntity?>;

    public class GetSocietyMasterByIdQueryHandler
        : IRequestHandler<GetSocietyMasterByIdQuery, SocietyMasterEntity?>
    {
        private readonly ISocietyMasterRepository _repository;

        public GetSocietyMasterByIdQueryHandler(ISocietyMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<SocietyMasterEntity> Handle(GetSocietyMasterByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetSocietyMasterById(request.SocietyId);
        }
    }
}
