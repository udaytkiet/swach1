using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using swach1.Application.Commands;
using swach1.Application.Queries;
using swach1.Core.Entities;

namespace swach1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductMasterController : ControllerBase    
    {
        private readonly IMediator _mediator;

        public ProductMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ FIXED Create Method
        [HttpPost("Add")]
        public async Task<ActionResult<ProductMasterEntity>> AddProductMaster(AddProductMasterCommand command)
        {
            var Product = await _mediator.Send(command);
            if (Product == null)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Failed to create Product"
                });
            }
            else
            {
                // ✅ Return the created entity and location header
                return Ok(new
                {
                    Success = true,
                    Message = "Product created successfully",
                    Product = Product
                });
            }
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<ProductMasterEntity>>> GetAllProductMaster()
        {
            try
            {
                var products = await _mediator.Send(new GetAllProductMasterQuery());

                return Ok(new
                {
                    Success = true,
                    Message = "All Products retrieved successfully",
                    Societies = products
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Single/{id}")]
        public async Task<ActionResult<ProductMasterEntity>> GetProductMasterById(string id)
        {
            if (!Guid.TryParse(id, out var ProductId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid ProductId"
                });
            }

            var Product = await _mediator.Send(new GetProductMasterByIdQuery(ProductId));

            if (Product == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = "Product Not Found successfully",
                });

            }
            else
            {
                return Ok(new
                {
                    Success = true,
                    Message = "Product retrieved successfully",
                    Product = Product
                });
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateProductMaster(string id, UpdateProductMasterCommand command)
        {
            if (!Guid.TryParse(id, out var ProductId))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid ProductId"
                });
            }

            var result = await _mediator.Send(command);
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Product with ID {ProductId} Updated successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Product with ID {ProductId} not found"
                });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteProductMaster(string id)
        {
            if (!Guid.TryParse(id, out var Productid))
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid ProductId"
                });
            }
            var result = await _mediator.Send(new DeleteProductMasterCommand(Productid));
            if (result == true)
            {
                return Ok(new
                {
                    Success = true,
                    Message = $"Product with ID {Productid} Deleted successfully"
                });
            }
            else
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Product with ID {Productid} not found"
                });
            }
        }
    }
}
