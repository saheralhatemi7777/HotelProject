using Hotel.Application.DTOs.GuestDto;
using Hotel.Application.DTOs.GuestDto.FilteringDataDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class GuestsServces:IGuestsServces
    {
        private readonly IGuestsReposetory _reposetory;
        private readonly ApplicationDBContext _context;
        public GuestsServces(ApplicationDBContext context, IGuestsReposetory reposetory) 
        {
            _context = context;
            _reposetory = reposetory;
        }

        public async Task<Guid> CreateGuests(CreateGuestDtos req, CancellationToken token = default)
        {
            var G = new Guest
            {
                GuestsId = req.GuestsId,
                Name = req.Name,
                Email = req.Email,
                PhoneNumber = req.PhoneNumber,
                Address = req.Address,
                Gendar = req.Gendar,
                IdentificationNumber = req.IdentificationNumber,
                IDType = req.IDType,
                CountPersons = req.CountPersons,
                UserId = req.UserId,
            };

            await _reposetory.AddAsync(G);
            await _context.SaveChangesAsync();
            return G.GuestsId;
        }

        public async Task<bool> DeleteGuest(Guid guid)
        {
            var guest =await _reposetory.GetAsync(guid);
            if (guest == null)return false;
            await _reposetory.DeleteAssync(guest);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShowGuestDtos>> FilteringData(FilterGuetsDto filter)
        {
            return await _reposetory.FilteringData(filter);
        }

        public async Task<Guest> GetGuest(Guid guid)
        {
            var guest = await _reposetory.GetAsync(guid);
            if (guest is null) return null;
            return guest;
        }

        public async Task<IEnumerable<ShowGuestDtos>> GetGuest(CancellationToken token = default)
        {
            return await _reposetory.GetAllguest();
        }

        public async Task<ShowGuestDtos> GetGuestByName(string guName)
        {
            return await _reposetory.GetGuestByName(guName);    
        }

        public async Task<bool> UpdateGuest(Guid guid, UpdateGuestDto update, CancellationToken token = default)
        {
            var g =await _reposetory.GetAsync(guid);

            if (g is  null)return false;

            g.Name = update.Name;
            g.Email = update.Email;
            g.PhoneNumber = update.PhoneNumber;
            g.Address = update.Address;
            g.IdentificationNumber = update.IdentificationNumber;
            g.CountPersons = update.CountPersons;
            g.Gendar = update.Gendar;
            g.IDType = update.IDType;
            g.UserId = update.UserId;

            await _reposetory.UpdateAsync(g);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
