using Hotel.Application.DTOs.GuestDto;
using Hotel.Application.DTOs.GuestDto.FilteringDataDto;
using Hotel.Application.Intarface.Serveces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {

        private readonly IGuestsServces _servces;
        public GuestController(IGuestsServces servces){_servces = servces;}


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetAllGuest")]
        public async Task<ActionResult<IEnumerable<List<ShowGuestDtos>>>> GetAllGuest()
        {
            var guest = await _servces.GetGuest();
            if (guest is null) return BadRequest();
            return Ok(guest);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetGuestByName")]
        public async Task<ActionResult<ShowGuestDtos>> GetGuestByName(string Gname)
        {
            if (string.IsNullOrEmpty(Gname)) return BadRequest("طلب فارغ تحقق من البيانات المرسله");
            var guest = await _servces.GetGuestByName(Gname);
            if (guest is null) return BadRequest("لا يوجد بيانات بهذ الاســم");
            return Ok(guest);
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetGuestById")]
        public async Task<ActionResult<ShowGuestDtos>> GetGuestById(Guid Id)
        {
            if (string.IsNullOrEmpty(Id.ToString())) return BadRequest("طلب فارغ تحقق من البيانات المرسله");
            var guest = await _servces.GetGuest(Id);
            if (guest is null) return BadRequest("لا يوجد بيانات بهذ الاســم");
            return Ok(guest);
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("CreateGuest")]
        public async Task<ActionResult<Guid>> CreateGuest(CreateGuestDtos dtos)
        {
            var guest = await _servces.CreateGuests(dtos);
            return Ok(guest);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPut("UpdateGuest")]
        public async Task<ActionResult<bool>> UpdateGuest(Guid Id, UpdateGuestDto dtos)
        {
            var guest = await _servces.UpdateGuest(Id,dtos);
            if (guest is false) return BadRequest();
            return Ok(guest);
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("DeleteGuest")]
        public async Task<ActionResult<bool>> DeleteGuest(Guid Id)
        {
            var guest = await _servces.DeleteGuest(Id);
            if (guest is false) return BadRequest();
            return Ok(guest);
        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetAllGuestWithFilteringData")]
        public async Task<ActionResult<ShowGuestDtos>> GetAllGuestWithFilteringData([FromQuery]FilterGuetsDto filter)
        {
            var guest = await _servces.FilteringData(filter);
            if (guest is null) return BadRequest();
            return Ok(guest);
        }

    }
}
