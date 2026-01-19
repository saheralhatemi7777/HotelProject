using Hotel.Application.DTOs.RoomDtos;
using Hotel.Application.DTOs.RoomDtos.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IRoomReposetory:IGenarcReposetory<Rooms>
    {

        /// <summary>
        /// عرض جميع بيانات الغرف بدون فلترة
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ShowAllRoomDto>> ShowAllRooms();

        /// <summary>
        /// مع فلترة
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowAllRoomDto>> FilterRooms(FilterRoomDto dto);


    }
}
