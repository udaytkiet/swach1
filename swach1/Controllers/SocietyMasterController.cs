using MediatR;
using Microsoft.AspNetCore.Mvc;
using swach1.Application.Commands;
using swach1.Application.Queries;
using swach1.Core.Entities;
using System.Net.Sockets;

namespace swach1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocietyMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SocietyMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ FIXED Create Method
        [HttpPost("Add")]
        public async Task<ActionResult<SocietyMasterEntity>> AddSocietyMasterAsync(AddSocietyMasterCommand command)
        {
            var society = await _mediator.Send(command);
            if (society == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Failed to create society"
                });
            }
            else
            { 
                // ✅ Return the created entity and location header
                return Ok(new
                {
                    Success = true,
                    Message = "Society created successfully",
                    Society = society
                });
            }
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<SocietyMasterEntity>>> GetAllSocietyMaster()
        {
            try
            {
                var societies = await _mediator.Send(new GetAllSocietyMasterQuery());

                return Ok(new
                {
                    Success = true,
                    Message = "All Societies retrieved successfully",
                    Societies = societies
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Single/{id}")]
        public async Task<ActionResult<SocietyMasterEntity>> GetSocietyMasterById(string id)
        {
            if (!Guid.TryParse(id, out var societyId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid SocietyId"
                });
            }

            var society = await _mediator.Send(new GetSocietyMasterByIdQuery(societyId));
            
            if (society == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Society Not Found successfully",                    
                });

            }
            else
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Society retrieved successfully",
                    Society = society
                });
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(string id, UpdateSocietyMasterCommand command)
        {
            if (!Guid.TryParse(id, out var societyId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid SocietyId"
                });
            }

            var result = await _mediator.Send(command);
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Society with ID {societyId} Updated successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Society with ID {societyId} not found"
                });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!Guid.TryParse(id, out var societyId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid SocietyId"
                });
            }
            var result = await _mediator.Send(new DeleteSocietyMasterCommand(societyId));
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Society with ID {societyId} Deleted successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Society with ID {societyId} not found"
                });
            }                
        }
    }
}
