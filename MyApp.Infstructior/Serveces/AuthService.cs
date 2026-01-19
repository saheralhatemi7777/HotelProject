using Hotel.Application.DTOs.AuthDto;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Wasfaty.Application.Interfaces;

namespace Hotel.Infstructior.Services
{
    public class AuthService : IAuthService
    {

        #region constoractor
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _config;

        public AuthService(ApplicationDBContext context, IConfiguration config)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        #endregion

        #region Login

        #endregion

        #region Login

        /// <summary>
        /// تسجيل الدخول والتحقق من المستخدم وتوليد JWT
        /// </summary>
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            string email = request.Email.Trim();
            string password = request.Password.Trim();

            // البحث عن المستخدم بالبريد الإلكتروني
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

            if (user == null) return null;

            // التحقق من كلمة المرور المشفرة
            var dat = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            // توليد التوكن
            string token = GenerateJwtToken(user);

            return new LoginResponse
            {
                Token = token,
                UserId = user.UsersId,
                Email = dat.ToString(),
                Role = user.Role.ToString()

            };
        }

        #endregion

        #region JWT Helper

        /// <summary>
        /// توليد JWT للمستخدم بناءً على Role و Claims
        /// </summary>
        private string GenerateJwtToken(Users user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UsersId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion


        #region Password Management (Optional)

        /// <summary>
        /// تعديل كلمة المرور
        /// </summary>
        public async Task<bool> EditPasswordAsync(RequestEditPasswordDto request)
        {
            try
            {
                if (request is null)
                    return false;

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user is null)
                    return false;
                else
                {
                    // تشفير كلمة المرور الجديدة
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        #endregion
    }
}
