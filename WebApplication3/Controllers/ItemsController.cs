using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.ItemsDto.FiltringDto;
using Hotel.Application.Intarface.Serveces;
using Hotel.Infstructior.Migrations;
using Hotel.Infstructior.Serveces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IitemsServces _servces;
        public ItemsController(IitemsServces servces)
        {
            this._servces = servces;
        }
        //HttpGet: Get All 
        [HttpGet("GetAllItems")]
        public async Task<ActionResult<IEnumerable<ItemsDtos>>> GetAllItems()
        {
            var items = await _servces.GetAllItemsAsync();
            if (items == null) return BadRequest(items);
            return Ok(items);
        }

        //HttpGet: Get Items By Id
        [HttpGet("GetDetilsItemsById")]
        public async Task<ActionResult<ItemsDtos>> GetDetilsItemsById(int Id)
        {
            if (Id < 0) 
                return BadRequest("طلب بيانات خاطئ");
            var items = await _servces.GetDetilstemsByIdAsync(Id);
            if (items is null) return BadRequest(items);
            return Ok(items);
        }

        [HttpGet("GetDetilsItemsByName")]
        public async Task<ActionResult<ItemsDtos>> GetDetilsItemsByName(string Name)
        {
            if (Name is null)
                return BadRequest("طلب بيانات خاطئ");
            var items = await _servces.GetDetilstemsByNameServces(Name);
            if (items is null) return BadRequest(items);
            return Ok(items);
        }

        //HttpGet : Get All Items With Filttering
        [HttpGet("GetAllItemsWithFiltering")]
        public async Task<ActionResult<IEnumerable<ItemsDtos>>> GetAllItemsWithFiltering([FromQuery]ShowAllItemsWithFilteringDataDto filter)
        {
            var items = await _servces.FilteringData(filter);
            if (items == null) return BadRequest(items);
            return Ok(items);
        }

        //HttpPost:Create New Items
        [HttpPost("CreateItems")]
        public async Task<ActionResult<int>>CreateItems(AddStockItemDto create)
        {
            if(string.IsNullOrEmpty(create.Name) || create.Unit ==0 || create.ProductPrice ==0 )
            {
                return BadRequest("تحقق من صحة البيانات");
            }
            var items = await _servces.CreateItemsAsync(create);
            if (items == 0) return BadRequest(items);
            return Ok(items);
        }


        //HttpPut:Update Items Data
        [HttpPut("Updateitems")]
        public async Task<ActionResult<bool>> Updateitems(int Id, UpdateStockItemDto item)
        {
            if(string.IsNullOrEmpty(item.Name) || !item.Unit.HasValue || !item.ProductPrice.HasValue)
            {
                return BadRequest("تحقق من صحة البيانات عند الطلب");    
            }


            if (item is null) return BadRequest("Invalid Data In This request");

            var items = await _servces.UpdateItemsAsync(Id, item);
            if (items is false) return BadRequest("حدث خطاء اثناء التحديث");
            return Ok(items);
        }


        //HttpPut:Update Unit Of Items
        [HttpPut("UpdateUnitOfitems")]
        public async Task<ActionResult<bool>> UpdateUnitOfitems(int Id,UpdateUnitOfItems item)
        {
            if(item is null) return BadRequest("Invalid Data In This request");

            var items = await _servces.UpdateUnitOfItems(Id,item);
            if (items is false) return BadRequest("حدث خطاء اثناء التحديث");
            return Ok(items);
        }


        //HttpDelete:Delete  Items
        [HttpDelete("DeleteItems")]
        public async Task<ActionResult<bool>> DeleteItems(int Id)
        {
            if (Id is 0 || Id is -1) return BadRequest("Invalid Data In This request");

            var items = await _servces.DeleteItemsAsync(Id);
            if (items is false) return BadRequest("حدث خطاء اثناء التحديث");
            return Ok(items);
        }

    }
}
