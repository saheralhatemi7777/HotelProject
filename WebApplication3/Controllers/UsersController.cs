using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.DTOs.UsersDtos.FilteringDataDto;
using Hotel.Application.Features.Users.Request.Queries;
using Hotel.Application.Intarface.Serveces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


//Admin Dashbord
//[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{


    private readonly IUserServces _servces;
    public UsersController(IUserServces servces){ _servces=servces;}
    // GET: api/Users

    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("GetAllUsersServces")]
    public async Task<ActionResult<List<UsersDto>>> GetAllUsersServces()
    {

        var command = await _servces.GetAllUsersAsync();
        return Ok(command);

    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("GetUsersBiIdServces")]

    public async Task<ActionResult<UsersDto>> GetUsersBiIdServces(Guid Id)
    {
        var command = await _servces.GetUsersByIdAsync(Id);
        if (command == null) return BadRequest();

        return Ok(command);
    }
   
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    
    [HttpGet("GetAllUsersServcesWithFiltering")]
    public async Task<ActionResult<List<UsersDto>>> GetAllUsersServcesWithFiltering([FromQuery]FilterUsersData filter)
    {
        var command = await _servces.FilteringUsersData(filter);
        if (command == null) return BadRequest();
        return Ok(command);

    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]

    [HttpGet("GetAllUsersServcesByName")]
    public async Task<ActionResult<UsersDto>> GetAllUsersServcesByName(string name)
    {
        if(name == null) return BadRequest("Invalid Name");
        var command = await _servces.GetDeteilsUsersByName(name);
        if (command == null) return BadRequest("");
        return Ok(command);

    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // GET: api/Users
    [HttpPost("CreateUsers")]
    public async Task<ActionResult<UsersDto>> CreateUsersCreateUsers(CreateUsersRequest request)
    {
        if (string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.LastName) || string.IsNullOrEmpty(request.Phone) || string.IsNullOrEmpty(request.Address) || string.IsNullOrEmpty(request.Phone))
        {
            return BadRequest("بيانات مستخدم غير مكتمله");
        }
        var _Responseadded =await _servces.CreateUserAsync(request);
        if (_Responseadded is null) return BadRequest($"this User olredy has Account :  {request.Name}");
        return Ok(_Responseadded);

    }

    // Put: api/Users

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("UpdateUsersData")]
    public async Task<ActionResult<bool>> UpdateUsersData(Guid Id,UpdateUsersRequest request)
    {
        if (string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.LastName) || string.IsNullOrEmpty(request.Phone) || string.IsNullOrEmpty(request.Address) || string.IsNullOrEmpty(request.Phone))
        {
            return BadRequest("بيانات مستخدم غير مكتمله");
        }
        var Response = await _servces.UpdateUserAsync(Id,request);
        if (Response == false) return BadRequest("Upadteed Users Error");
        return Ok(Response);
    }

    // Delete: api/Users

    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpDelete("DeleteUser")]

    
    public async Task<ActionResult<bool>> DeleteUser(Guid Id)
    {
        var response = await _servces.DeleteUserAsync(Id);
        if (response == false) return BadRequest();
        return Ok(response);
    }


}
