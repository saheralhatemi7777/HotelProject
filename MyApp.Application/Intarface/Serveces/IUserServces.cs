using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.DTOs.UsersDtos.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IUserServces
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        Task<UsersDto> CreateUserAsync(CreateUsersRequest request, CancellationToken Token = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="request"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        Task<bool> UpdateUserAsync(Guid guid,UpdateUsersRequest request, CancellationToken Token = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> DeleteUserAsync(Guid userId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ShowUsersDto> GetUsersByIdAsync(Guid userId);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Users>> GetAllUsersAsync();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>

        Task<Users> GetDeteilsUsersByName(string Name);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowUsersDto>> FilteringUsersData(FilterUsersData filter);


    }
}
