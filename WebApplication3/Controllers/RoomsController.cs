using AutoMapper.Features;
using Hotel.Application.DTOs.RoomDtos;
using Hotel.Application.DTOs.RoomDtos.FilteringDataDto;
using Hotel.Application.Intarface.Serveces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Net.NetworkInformation;

namespace Hotel.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly  IRoomServces _servces;
        public RoomsController(IRoomServces servces){ _servces = servces;}

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        [HttpGet("GetAllRooms")]
        public async Task<ActionResult<IEnumerable<List<ShowAllRoomDto>>>> GetAllRooms()
        {
            var response = await _servces.ShowAllRooms();
            if (response == null) return BadRequest(response);
            return Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        [HttpGet("GetAllRoomsById")]
        public async Task<ActionResult<ShowAllRoomDto>> GetAllRoomsById(Guid Id)
        {
            var response = await _servces.GetDeteilsRoom(Id);
            if (response == null) return BadRequest(response);
            return Ok(response);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        [HttpGet("FilterRoomData")]
        public async Task<ActionResult<IEnumerable<ShowAllRoomDto>>> FilterRoomData([FromQuery] FilterRoomDto filter)
        {
            var result = await _servces.FilterRooms(filter);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        [HttpPost("CreateRoom")]
        public async Task<ActionResult<RoomDtos>> CreateRoom(CreateRoomDto request)
        {
            var room = await _servces.CreateRoomAsync(request);
            if (room == null) return BadRequest();
            return Ok(room);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
        [HttpPut("UpdateRooms")]
        public async Task<ActionResult<bool>> UpdateRooms(Guid Id,UpdateRoomDto request)
        {
            var response = await _servces.UpdateRoomAsync(Id, request);
            if(response ==false)return BadRequest(response);
            return Ok(response);

        }

        [HttpPut($"UpdateStatus")]
        public async Task<ActionResult<bool>> UpdateStatus(UpdateStatusDto dto)
        {
            var room= await _servces.UpdateStatus(dto.RoomId, dto.Status);
            if (room is false) return BadRequest();
            return Ok(room);
        }
    }
}
