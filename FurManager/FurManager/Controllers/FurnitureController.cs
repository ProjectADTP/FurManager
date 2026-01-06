using FurManager.Application.Services;
using FurManager.Contracts;
using FurManager.Core.Models;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FurManager.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class FurnitureController : ControllerBase
    {
        private readonly IFurnitureService _furnitureService;

        public FurnitureController(IFurnitureService furnitureService)
        {
            _furnitureService = furnitureService;
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateFurniture([FromBody] FurnitureRequest request)
        {
            var (furniture, error) = Furniture.Create(Guid.NewGuid(),request.Name,request.Description,request.Price);

            if (!string.IsNullOrEmpty(error))
            { 
                return BadRequest(error);
            }

            var furnitureId =  await _furnitureService.CreateFurniture(furniture);

            return Ok(furnitureId);
        }

        [HttpGet]
        public async Task<ActionResult<List<FurnitureResponse>>> GetFurniture()
        {
            var furnitures = await _furnitureService.GetAllFurniture();

            var respose = furnitures.Select(fur => new FurnitureResponse(fur.Id, fur.Name, fur.Description, fur.Price));

            return Ok(respose);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateFurnitures(Guid id, [FromBody] FurnitureRequest request)
        {
            var furnitureId = await _furnitureService.UpdateFurniture(id, request.Name, request.Description, request.Price);

            return Ok(furnitureId);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteFurnitures(Guid id)
        {
            var furnitureId = await _furnitureService.DeleteFurniture(id);

            return Ok(furnitureId);
        }
    }
}
