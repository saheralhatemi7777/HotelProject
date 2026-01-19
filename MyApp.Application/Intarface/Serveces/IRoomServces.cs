using Hotel.Application.DTOs.RoomDtos;
using Hotel.Application.DTOs.RoomDtos.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IRoomServces 
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="room"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        Task<Guid> CreateRoomAsync(CreateRoomDto room, CancellationToken Token = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="room"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        Task<bool> UpdateRoomAsync(Guid guid,UpdateRoomDto room, CancellationToken Token = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roomId"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        Task<bool> DeleteRoomAsync(Guid roomId, CancellationToken Token = default);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        Task<RoomDtos> GetDeteilsRoom(Guid guid);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ShowAllRoomDto>> ShowAllRooms();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowAllRoomDto>> FilterRooms(FilterRoomDto filter);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<bool> UpdateStatus(Guid guid,string status);


    }
}
