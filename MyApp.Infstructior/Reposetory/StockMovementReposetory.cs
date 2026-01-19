using Hotel.Application.DTOs.InventoryDto;
using Hotel.Application.DTOs.StockMovementDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hotel.Infstructior.Reposetory
{
    public class StockMovementReposetory : GenarcReposetory<StockMovement>, IStockMovementReposetory
    {
        public StockMovementReposetory(ApplicationDBContext context):base(context) { }

        public async Task<ShowStockMovementDto> GetDetilsStockMovementByIdAsync(int Id)
        {
            var Query = _context.StockMovements
                 .Include(i => i.Item)
                 .Include(u => u.Users).Where(u=> u.Id == Id);

            


            return await Query.Select(g => new ShowStockMovementDto
            {
                Id = g.Id,
                ItemName = g.Item.Name,
                Type = g.Type.ToString(),
                Quantity = g.Quantity,
                Note = g.Note,
                Date = g.Date,
                UserName = g.Users.Name,
            }).FirstAsync();
        }

        public async Task<IEnumerable<ShowStockMovementDto>> GetStockMovementAsync(FilterStockMovementDto filter)
        {
            var Query =  _context.StockMovements
                .Include(i => i.Item)
                .Include(u => u.Users).AsQueryable();

            if (!string.IsNullOrEmpty(filter.ItemName))Query = Query.Where(i => i.Item.Name.Contains(filter.ItemName));
            if (!string.IsNullOrEmpty(filter.UserName))Query = Query.Where(i => i.Users.Name.Contains(filter.UserName)); 
            if (filter.Quantity.HasValue) Query = Query.Where(i => i.Quantity ==(filter.Quantity));

            
            return await Query.Select(g => new ShowStockMovementDto
            {
                Id = g.Id,
                ItemName = g.Item.Name,
                Type = g.Type.ToString(),
                Quantity = g.Quantity,
                Note = g.Note,
                Date = g.Date,
                UserName =g.Users.Name,
            }).ToListAsync();

        }
    }
}
