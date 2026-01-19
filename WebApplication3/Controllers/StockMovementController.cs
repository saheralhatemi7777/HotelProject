using Hotel.Application.DTOs.InventoryDto;
using Hotel.Application.DTOs.StockMovementDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementController : ControllerBase
    {
        private readonly IStockMovementServces _servces;
        public StockMovementController(IStockMovementServces servces) 
        {
           this._servces = servces;
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetAllStockMovement")]
        public async Task<ActionResult<IEnumerable<ShowStockMovementDto>>> GetAllStockMovement([FromQuery] FilterStockMovementDto filter)
        { 
            var response = await _servces.GetStockMovementAsync(filter);
            if (response == null) return BadRequest();
            return Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetDetilsStockMovementById")]
        public async Task<ActionResult<IEnumerable<ShowStockMovementDto>>> GetDetilsStockMovementById(int Id)
        {
            var response = await _servces.GetDetilsStockMovementByIdAsync(Id);
            if (response == null) return BadRequest();
            return Ok(response);
        }



        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("CreateStockMovement")]
        public async Task<ActionResult<int>> CreateInventory(AddStockMovementDto create)
        {
            if (create.ItemId == 0 || create.ItemId == -1 || string.IsNullOrEmpty(create.Note))
            {
                return BadRequest("تحقق من صحة البيانات");
            }
            var response = await _servces.CreateAsync(create);
            if (response == 0) return BadRequest();
            return Ok(response);
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPut("UpdateStockMovement")]
        public async Task<ActionResult<bool>> UpdateInventory(int Id, UpdateStockMovementDto update)
        {
            var response = await _servces.UpdateAsync(Id,update);
            if (response == false) return BadRequest();
            return Ok(response);
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("DeleteStockMovement")]
        public async Task<ActionResult<bool>> DeleteInventory(int Id)
        {
            var response = await _servces.DeleteAsync(Id);
            if (response == false) return BadRequest();
            return Ok(response);
        }


    }
}
