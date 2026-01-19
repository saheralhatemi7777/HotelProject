using Azure.Core;
using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.DTOs.UsersDtos.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class UserServces : IUserServces
    {
        #region Constoractor
        private readonly IUserReposetory _reposetory;
        private readonly ApplicationDBContext _context;

        public UserServces(ApplicationDBContext context, IUserReposetory reposetory)
        {
            _context = context;
            _reposetory = reposetory;
        }

        #endregion

        #region CRUD

        /// <summary>
        /// اضافة مستخدمين
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<UsersDto> CreateUserAsync(CreateUsersRequest request, CancellationToken cancellationToken = default)
        {
            // تحقق من عدم وجود مستخدم بنفس الاسم (أو يمكن التحقق بالإيميل لتجنب التكرار)
            var existingUser = await _reposetory.GetDeteilsUsersByName(request.Name);
            if (existingUser is not null)
                return null; // المستخدم موجود بالفعل

            // إنشاء كائن المستخدم الجديد
            var newUser = new Users
            {
                UsersId = Guid.NewGuid(),
                Name = request.Name.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim().ToLower(), // تخزين البريد بشكل موحد
                Phone = request.Phone.Trim(),
                Address = request.Address.Trim(),
                Role = request.RoleId,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password.Trim()),
                Salary = request.Salary,
                Department = request.Department?.Trim(),
                UserImage = request.UserImage
            };

            // إضافة المستخدم للـ DB
            await _reposetory.AddAsync(newUser);
            await _context.SaveChangesAsync(cancellationToken);

            // إعادة DTO للمستخدم (لا تعيد كلمة المرور المشفرة)
            return new UsersDto
            {
                UsersId = newUser.UsersId,
                Name = newUser.Name,
                LastName = newUser.LastName,
                Email = newUser.Email,
                Phone = newUser.Phone,
                Address = newUser.Address,
                RoleId = newUser.Role,
                UserImage = newUser.UserImage,
                Salary = newUser.Salary,
                Department = newUser.PasswordHash,
            };
        }

        /// <summary>
        /// تعديل بيانات المستخدمين 
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="request"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        public async Task<bool> UpdateUserAsync(Guid Id,UpdateUsersRequest request, CancellationToken Token = default)
        {
            //
            var u =await _reposetory.GetAsync(Id);
            if(u == null)return false;
            //
            u.Name = request.Name;
            u.LastName = request.LastName;
            u.Email = request.Email;
            u.Phone = request.Phone;
            u.Address = request.Address;
            u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            u.Role = request.RoleId;
            u.Salary = request.Salary;
            u.Department = request.Department;
            u.UserImage = request.UserImage;
            //
            await _reposetory.UpdateAsync(u);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// حذف بيانات المستخدمين
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            var D = await _reposetory.GetAsync(userId);
            if(D == null) return false;

            if (_reposetory.DeleteAssync(D) != null)
            {
                await _context.SaveChangesAsync();
            }

            return true;
        }

        /// <summary>
        /// عرض بيانات المستهدمين بدون فلتره
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Users>> GetAllUsersAsync()
        {
            return await  _reposetory.GetAllAsync();
        }

        #endregion

        #region Functions PrivetForUser
        public async Task<ShowUsersDto> GetUsersByIdAsync(Guid userId)
        {
            return await _reposetory.GetUsersByIdAsync(userId);
           
        }

        public async Task<Users> GetDeteilsUsersByName(string Name)
        {
            return await _reposetory.GetDeteilsUsersByName(Name);
        }

        public async Task<IEnumerable<ShowUsersDto>> FilteringUsersData(FilterUsersData filter)
        {
            return await _reposetory.FilteringUsersData(filter);
        }

        #endregion
    }
}
