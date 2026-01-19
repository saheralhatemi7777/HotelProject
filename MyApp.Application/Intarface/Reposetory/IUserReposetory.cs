using Hotel.Application.DTOs.UsersDtos;
using Hotel.Application.DTOs.UsersDtos.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IUserReposetory:IGenarcReposetory<Users>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<List<Users>> GetUsersAsync();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ShowUsersDto> GetUsersByIdAsync(Guid userId);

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
