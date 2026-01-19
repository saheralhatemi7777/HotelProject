using Hotel.Application.DTOs.GuestDto;
using Hotel.Application.DTOs.GuestDto.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Reposetory
{
    public class GuestsReposetory:GenarcReposetory<Guest>,IGuestsReposetory
    {

        public GuestsReposetory(ApplicationDBContext context):base(context){}

        //FilteringGuestsData
        public async Task<IEnumerable<ShowGuestDtos>> FilteringData(FilterGuetsDto filter)
        {
            var query = _context.guests
                .Include(g => g.Users).AsQueryable();

            if (!string.IsNullOrEmpty(filter.Name))
                query = query.Where(g => g.Name.Contains(filter.Name));

            if (!string.IsNullOrEmpty(filter.Address))
                query = query.Where(g => g.Address.Contains(filter.Address));

            if (!string.IsNullOrEmpty(filter.PhoneNumber))
                query = query.Where(g => g.PhoneNumber.StartsWith(filter.PhoneNumber));

            if (filter.IdentificationNumber.HasValue)
                query = query.Where(g => g.IdentificationNumber == filter.IdentificationNumber);

            if (!string.IsNullOrEmpty(filter.Email))
                query = query.Where(g => g.Email.Contains(filter.Email));

            if (filter.Gendar.HasValue)
                query = query.Where(g => g.Gendar == filter.Gendar);

            return query.Select(g => new ShowGuestDtos
                      { 
               GuestsId= g.GuestsId,
               Name=  g.Name,
               Email=  g.Email,
               PhoneNumber= g.PhoneNumber,
               Address= g.Address,
               Gendar= g.Gendar,
               CountPersons= g.CountPersons,
               IdentificationNumber= g.IdentificationNumber,
               IDType= g.IDType,
               UserName=g.Users.Name
               });
        }

        //Select All Guests
        public async Task<IEnumerable<ShowGuestDtos>> GetAllguest()
        {
            var guets =await _context.guests
                .Include(g => g.Users)
                .Select(g => new ShowGuestDtos{
                    GuestsId = g.GuestsId,
                    Name = g.Name,
                    Email = g.Email,
                    PhoneNumber = g.PhoneNumber,
                    Address = g.Address,
                    Gendar = g.Gendar,
                    CountPersons = g.CountPersons,
                    IdentificationNumber = g.IdentificationNumber,
                    IDType = g.IDType,
                    UserName = g.Users.Name
                }).ToListAsync();
            return guets;
        }

        public  async Task<ShowGuestDtos?> GetGuestByName(string guName)
        {
            var query = _context.guests
                .Include(g => g.Users).AsQueryable();
            if(!string.IsNullOrEmpty(guName))
                query = query.Where(u=>u.Name.Contains(guName));
            return await query.Select(g=> new ShowGuestDtos {
                GuestsId = g.GuestsId,
                Name = g.Name,
                Email = g.Email,
                PhoneNumber = g.PhoneNumber,
                Address = g.Address,
                Gendar = g.Gendar,
                CountPersons = g.CountPersons,
                IdentificationNumber = g.IdentificationNumber,
                IDType = g.IDType,
                UserName = g.Users.Name
            }).FirstOrDefaultAsync();

        }
    }
}
