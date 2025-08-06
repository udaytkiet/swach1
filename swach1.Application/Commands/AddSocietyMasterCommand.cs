using MediatR;
using swach1.Core.Entities;
using swach1.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Application.Commands
{
    public record AddSocietyMasterCommand(
            string SocietyName,
            string Address1,
            int PinCode,
            string PersonName,
            string MobileNo,
            string LandlineNo,
            string EmailId,
            int NoofFlats,
            string TypeofFlat
        ) : IRequest<SocietyMasterEntity>;

        public class AddSocietyMasterCommandHandler : IRequestHandler<AddSocietyMasterCommand, SocietyMasterEntity>
        {
            private readonly ISocietyMasterRepository _repository;

            public AddSocietyMasterCommandHandler(ISocietyMasterRepository repository)
            {
                _repository = repository;
            }

            public async Task<SocietyMasterEntity> Handle(
                AddSocietyMasterCommand request,
                CancellationToken cancellationToken)
            {
                var society = new SocietyMasterEntity
                {
                    SocietyId = Guid.NewGuid(),
                    SocietyName = request.SocietyName,
                    Address1 = request.Address1,
                    PinCode = request.PinCode,
                    PersonName = request.PersonName,
                    MobileNo = request.MobileNo,
                    LandlineNo= request.LandlineNo,
                    EmailId = request.EmailId,
                    NoofFlats = request.NoofFlats,
                    TypeofFlat = request.TypeofFlat
                };

                return await _repository.AddSocietyMasterAsync(society);
            }
        }
    }
