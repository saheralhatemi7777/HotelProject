using Hotel.Application.DTOs.AuthDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wasfaty.Application.Interfaces;

namespace Hotel.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        #region Constoractor
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        #endregion
        #region Authraization

        /// <summary>
        /// تسجيل دخول المستخدمين
        /// </summary>
        /// <param name="request"></param>
        /// <returns>تعيد توكن للرقم المدخل</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null) return BadRequest("لا يوجد بيانات");
            return Ok(result);
        }

        ////[Authorize(Roles = "Admin")]
        //[HttpGet("admin-only")]

        //public IActionResult AdminOnly()
        //{
        //    return Ok("مرحبا أيها المشرف");
        //}


        /// <summary>
        /// تعديل كلمة مرور المستخدم
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut(Name = "EditUserPassword")]
        public async Task<ActionResult<bool>> EditUserPassword(RequestEditPasswordDto request)
        {
            if (string.IsNullOrEmpty(request.Password))
                return BadRequest("لا يوجد بيانات تحقق من صحة بيانات الطلب");

            var response = await _authService.EditPasswordAsync(request);

            if (!response)
                return BadRequest(response);

            return Ok(response);
        }

        #endregion
    }
}
