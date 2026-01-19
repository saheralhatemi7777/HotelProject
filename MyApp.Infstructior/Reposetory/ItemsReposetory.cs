using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.ItemsDto.FiltringDto;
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
    public class ItemsReposetory:GenarcReposetory<Items>,IitemsReposetory
    {
        public ItemsReposetory(ApplicationDBContext context):base(context) { }

        public async Task<IEnumerable<ShowItemsDtos>> FilteringData(ShowAllItemsWithFilteringDataDto filter)
        {
            var Query = _context.Items
                .Include(i => i.StockMovements).AsQueryable();

            if(!string.IsNullOrEmpty(filter.Name))
                Query = Query.Where(i=>i.Name.Contains(filter.Name));

            if (filter.Unit.HasValue)
                Query = Query.Where(i => i.Unit == filter.Unit);

            if (filter.ProductPrice.HasValue)
                Query = Query.Where(i => i.ProductPrice == filter.ProductPrice);

            if (filter.ProductionDate.HasValue)
                Query = Query.Where(i => i.ProductionDate == filter.ProductionDate);

            if (filter.ExpirationDate.HasValue)
                Query = Query.Where(i => i.ExpirationDate == filter.ExpirationDate);


            return await Query
           .Select(g => new ShowItemsDtos
           {
             Id = g.Id,
             Name = g.Name,
             Unit = g.Unit,
             ProductPrice = g.ProductPrice,
             ExpirationDate = g.ExpirationDate,
             ProductionDate = g.ProductionDate,
            }).ToListAsync();

        }

        public async Task<Items> GetDetilstemsByIdAsync(int Id)
        {
            var data =await _context.Items.Where(i => i.Id == Id).FirstOrDefaultAsync();

            return data;
        }

        public async Task<Items> GetDetilstemsByNameAsync(string Name)
        {
            var data= await _context.Items.Where(i => i.Name.Contains(Name)).FirstOrDefaultAsync();

            return data;
        }
    }
}
