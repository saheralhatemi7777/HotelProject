using Hotel.Application.DTOs.RoomDtos;
using Hotel.Application.DTOs.RoomDtos.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Hotel.Infstructior.Reposetory
{
    public class RoomReposetory:GenarcReposetory<Rooms>,IRoomReposetory
    {
        public RoomReposetory(ApplicationDBContext context) : base(context) { }

        public async Task<IEnumerable<ShowAllRoomDto>> FilterRooms(FilterRoomDto filter)
        {
            //=========================================
            //فلترة البيانات
            //Contains فلترة حسب اول حرف من الاسم مثلا 
            //StartsWith تبداء بي 
            //=========================================

            var query = _context.Rooms
                .Include(r => r.users)
                .AsQueryable();
            //
            if (filter.RoomNumber.HasValue)
                query = query.Where(r => r.RoomNumber == filter.RoomNumber);

            if (!string.IsNullOrEmpty(filter.RoomType))
                query = query.Where(r => r.RoomType == filter.RoomType);

            if (!string.IsNullOrEmpty(filter.Floor))
                query = query.Where(r => r.Floor.StartsWith(filter.Floor));

            if (!string.IsNullOrEmpty(filter.Features))
                query = query.Where(r => r.Features.Contains(filter.Features));

            if (!string.IsNullOrEmpty(filter.RoomCapacity))
                query = query.Where(r => r.RoomCapacity.StartsWith(filter.RoomCapacity));

            if (filter.PriceRoom.HasValue)
                query = query.Where(r => r.PriceRoom ==filter.PriceRoom);

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(r => r.Status.StartsWith(filter.Status));

            if (!string.IsNullOrEmpty(filter.Descreption))
                query = query.Where(r => r.Descreption.Contains(filter.Descreption));

            if (!string.IsNullOrEmpty(filter.UserName))
                query = query.Where(r => r.users.Name.Contains(filter.UserName));

              return  query.Select(R => new ShowAllRoomDto
              {
                  RoomId = R.RoomId,
                  RoomNumber = R.RoomNumber,
                  RoomType = R.RoomType,
                  Floor = R.Floor,
                  Features = R.Features,
                  ImageRoom = R.imageRoom,
                  RoomCapacity = R.RoomCapacity,
                  PriceRoom = R.PriceRoom,
                  Status = R.Status,
                  Descreption = R.Descreption,
                  UserName = R.users.Name + R.users.LastName,
              });
        }

        

        public async Task<IEnumerable<ShowAllRoomDto>> ShowAllRooms()
        {
            //=============================
            //query Select All Rooms Data
            //=============================

            var rooms = await _context.Rooms
                .Include(r => r.users)
            .Select(R => new ShowAllRoomDto
            {
              RoomId = R.RoomId,
              RoomNumber = R.RoomNumber,
              RoomType = R.RoomType,
              Floor = R.Floor,
              Features = R.Features,
              ImageRoom = R.imageRoom,
              RoomCapacity = R.RoomCapacity,
              PriceRoom = R.PriceRoom,
              Status = R.Status,
              Descreption = R.Descreption,
              UserName = R.users.Name + R.users.LastName,
            }).ToListAsync();                

            return rooms;
        }

       
    }
}
