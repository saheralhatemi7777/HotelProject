using Hotel.Application.DTOs.InventoryDto;
using Hotel.Application.DTOs.StockMovementDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class StockMovementServces : IStockMovementServces
    {
        private readonly IStockMovementReposetory _reposetory;
        private readonly ApplicationDBContext _context;
        public StockMovementServces(IStockMovementReposetory reposetory, ApplicationDBContext context)
        {
            _reposetory = reposetory;
            _context = context;
        }

        public async Task<int> CreateAsync(AddStockMovementDto create)
        {
                var Stock = new StockMovement
                {
                  Quantity    = create.Quantity,
                  ItemId = create.ItemId,
                  Note = create.Note,
                  Type = create.Type,
                  Date=DateTime.UtcNow,
                  UserId = create.UserId,
                };
                await _reposetory.AddAsync(Stock);
                await _context.SaveChangesAsync();
            return Stock.Id;
        }


        public async Task<bool> DeleteAsync(int Id)
        {
            var Inventory = await _reposetory.GetAsync(Id);
            await _reposetory.DeleteAssync(Inventory);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ShowStockMovementDto> GetDetilsStockMovementByIdAsync(int Id)
        {
            return await _reposetory.GetDetilsStockMovementByIdAsync(Id);
        }

        public async Task<IEnumerable<ShowStockMovementDto>> GetStockMovementAsync(FilterStockMovementDto filter)
        {
            return await _reposetory.GetStockMovementAsync(filter);
        }

        public async Task<bool> UpdateAsync(int Id, UpdateStockMovementDto update)
        {
            var Stock = await _reposetory.GetAsync(Id);
            Stock.Quantity = update.Quantity;
            Stock.ItemId = update.ItemId;
            Stock.Note = update.Note;
            Stock.Date = DateTime.UtcNow;
            Stock.UserId = update.UserId;
            await _reposetory.UpdateAsync(Stock);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
