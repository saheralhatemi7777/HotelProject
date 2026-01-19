using AutoMapper.Features;
using Hotel.Application.DTOs.RoomDtos;
using Hotel.Application.DTOs.RoomDtos.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class RoomServces : IRoomServces
    {
        private readonly IRoomReposetory _reposetory;
        private readonly ApplicationDBContext _context;
        public RoomServces(ApplicationDBContext context,IRoomReposetory reposetory)
        {
            _context = context;
            _reposetory = reposetory;
            
        }
        public async Task<Guid> CreateRoomAsync(CreateRoomDto room, CancellationToken Token = default)
        {
            var R = new Rooms
            {

                RoomId = Guid.NewGuid(),
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                Descreption = room.Descreption,
                Features = room.Features,
                Floor = room.Floor,
                imageRoom = room.ImageRoom,
                RoomCapacity = room.RoomCapacity,
                Status = room.Status,
                PriceRoom = room.PriceRoom,
                UserId =Guid.Parse("08fa97f3-d943-457b-8f4c-e0b3b40c5706"),
            };

            await _reposetory.AddAsync(R);
            await _context.SaveChangesAsync();
            return R.RoomId;
        }

        public async Task<bool> DeleteRoomAsync(Guid roomId, CancellationToken Token = default)
        {
            var Room = await _reposetory.GetAsync(roomId);
            if (Room == null) return false;

            await _reposetory.DeleteAssync(Room);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShowAllRoomDto>> FilterRooms(FilterRoomDto filter)
        {
            var filteredRooms = await _reposetory.FilterRooms(filter);

            if (filteredRooms == null || !filteredRooms.Any())
                return Enumerable.Empty<ShowAllRoomDto>(); 
            return filteredRooms; 
        }


        public async Task<IEnumerable<Rooms>> GetAllRoomAsync()
        {
            return await _reposetory.GetAllAsync();
        }

        public async Task<RoomDtos> GetDeteilsRoom(Guid guid)
        {
            var R = await _reposetory.GetAsync(guid);
            if (R is null) return null;

            return new RoomDtos
            {
                RoomId = R.RoomId,
                RoomNumber = R.RoomNumber,
                RoomType = R.RoomType,
                Floor = R.Floor,
                Features = R.Features,
                ImageRoom = R.imageRoom,
                RoomCapacity = R.RoomCapacity,
                PriceRoom=R.PriceRoom,
                Status = R.Status,
                Descreption = R.Descreption,
                UserId = R.UserId,
            };
                
        }

        public async Task<IEnumerable<ShowAllRoomDto>> ShowAllRooms()
        {
            return await _reposetory.ShowAllRooms();
        }

        public async Task<bool> UpdateRoomAsync(Guid Id,UpdateRoomDto room , CancellationToken Token = default)
        {
            var R = await _reposetory.GetAsync(Id);
            if (R == null) return false;

            R.RoomNumber = room.RoomNumber;
            R.RoomType = room.RoomType;
            R.Floor = room.Floor;
            R.Features = room.Features;
            R.Descreption = room.Descreption;
            R.PriceRoom = room.PriceRoom;
            R.imageRoom = room.ImageRoom;
            R.RoomCapacity = room.RoomCapacity;
            R.Status = room.Status;
            R.UserId = room.UserId;

            await _reposetory.UpdateAsync(R);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateStatus(Guid Id,string status)
        {
            var Editstatus = await _reposetory.GetAsync(Id);
            if (Editstatus == null) return false;
            Editstatus.Status = status;
            await _reposetory.UpdateAsync(Editstatus);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
