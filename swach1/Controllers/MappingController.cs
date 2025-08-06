using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using swach1.Application.Commands;
using swach1.Application.Queries;
using swach1.Core.Entities;
using swach1.Infrastructure.Data;

namespace swach1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MappingController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AppDbContext _context;
        public MappingController(AppDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        // ✅ FIXED Create Method
        [HttpPost("Add")]
        public async Task<ActionResult<MappingEntity>> AddMapping(AddMappingCommand command)
        {
            var Mapping = await _mediator.Send(command);
            if (Mapping == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Failed to create Mapping"
                });
            }
            else
            {
                // ✅ Return the created entity and location header
                return Ok(new
                {
                    Success = true,
                    Message = "Mapping created successfully",
                    Mappings = Mapping
                });
            }
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<MappingEntity>>> GetAllMapping()
        {
            try
            {
                var productMasters = await _context.ProductMaster.ToListAsync();
                var societyMasters = await _context.SocietyMaster.ToListAsync();
                
                var Mappings = await _mediator.Send(new GetAllMappingQuery());
                
                return Ok(new
                {
                    Success = true,
                    Message = "All Mappings retrieved successfully",
                    data = Mappings,
                    data1 = societyMasters,
                    data2 = productMasters
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Single/{id}")]
        public async Task<ActionResult<MappingEntity>> GetMappingById(string id)
        {
            if (!Guid.TryParse(id, out var MappingId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid MappingId"
                });
            }

            var Mapping = await _mediator.Send(new GetMappingByIdQuery(MappingId));

            if (Mapping == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Mapping Not Found successfully",
                });

            }
            else
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Mapping retrieved successfully",
                    Mappings = Mapping
                });
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateMapping(string id, UpdateMappingCommand command)
        {
            if (!Guid.TryParse(id, out var MappingId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid MappingId"
                });
            }

            var result = await _mediator.Send(command);
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Mapping with ID {MappingId} Updated successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Mapping with ID {MappingId} not found"
                });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteMapping(string id)
        {
            if (!Guid.TryParse(id, out var Mappingid))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid MappingId"
                });
            }
            var result = await _mediator.Send(new DeleteMappingCommand(Mappingid));
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Mapping with ID {Mappingid} Deleted successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Mapping with ID {Mappingid} not found"
                });
            }
        }
    }
}
