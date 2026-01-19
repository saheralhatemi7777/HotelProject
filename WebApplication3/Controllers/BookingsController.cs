using Hotel.Application.DTOs.BookingsDto;
using Hotel.Application.DTOs.BookingsDto.FilteringDto;
using Hotel.Application.Intarface.Serveces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookServces _servces;
        public BookingsController(IBookServces servces){_servces = servces;}


        /// <summary>
        /// جلب بدون فلترة
        /// </summary>
        /// <returns></returns>

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetAllBooking")]
        public async Task<ActionResult<IEnumerable<List<ShowBookingsDtos>>>> GetAllBooking()
        {
            var response = await _servces.GetBookingAsync();
            if (response is null) return BadRequest(response);
            return Ok(response);
        }


        /// <summary>
        /// فلترة 
        /// </summary>
        /// <param name="filtering"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("FilteringBookingData")]
        public async Task<ActionResult<IEnumerable<List<ShowBookingsDtos>>>> FilteringBookingData([FromQuery]FilteringBookingDataDto filtering)
        {   
            var response = await _servces.FilteringBookingData(filtering);

            if (response is null) return BadRequest();

            return Ok(response);
        }


        /// <summary>
        /// اضافة بيانات الحجز
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("CreateBooking")]
        public async Task<ActionResult<int>> CreateBooking(CreateBookingDtos request)
        {
            if(string.IsNullOrEmpty(request.Status) || request is null)
            {
                return BadRequest("لا يوجد بيانات طلب خطاء");
            }
            var response = await _servces.CreateBooking(request);
            if(response is 0) return BadRequest(response);
            return Ok(response);
        }


        /// <summary>
        /// تعديل البيانات
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPut("UpdateBooking")]
        public async Task<ActionResult<IEnumerable<BookingDtos>>> UpdateBooking(int Id ,UpdateBookingDtos request)
        {
            var response = await _servces.UpdateBooking(Id,request);
            if (response is false) return BadRequest(response);
            return Ok(response);
        }


        /// <summary>
        /// حذف البيانات
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("DeleteBooking")]
        public async Task<ActionResult<IEnumerable<BookingDtos>>> DeleteBooking(int Id)
        {
            var response = await _servces.DeleteBooking(Id);
            if (response is false) return BadRequest(response);
            return Ok(response);
        }


        /// <summary>
        /// تعديل البيانات
        /// </summary>
        /// <param name="update"></param>
        /// <returns></returns>
        [HttpPut(Name = "UpdateSatatusBooking")]
        public async Task<ActionResult<bool>> UpdateSatatusBooking(UpdateBookingStatusDto update)
        {
            if (update.BokingId == -1)
            { return BadRequest("Invalid BookigId"); }
            if (string.IsNullOrEmpty(update.Status))
            { return BadRequest("Invalid Status Value"); }
            var Result =await _servces.UpdateSatatusBooking(update);
            if (Result is false)
            { return BadRequest("Invalid Booking"); }
            else
            {
                return Ok(Result);
            }
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("GetBookingbById")]
        public async Task<ActionResult<ShowBookingsDtos>> GetBookingbById(int Id)
        {
            if(Id == 0 || Id == -1)return BadRequest("");

            var response = await _servces.GetBookingByIdAsync(Id);
            if (response is null) return BadRequest(response);
            return Ok(response);
        }

    }
}
