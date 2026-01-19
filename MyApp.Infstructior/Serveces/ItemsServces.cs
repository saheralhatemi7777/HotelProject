using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.ItemsDto.FiltringDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Hotel.Infstructior.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class ItemsServces : IitemsServces
    {


        private readonly IitemsReposetory _reposetory;
        private readonly ApplicationDBContext _Context;

        public ItemsServces(ApplicationDBContext context, IitemsReposetory reposetory)
        {
            this._Context = context;
            this._reposetory = reposetory;
        }

        public async Task<int> CreateItemsAsync(AddStockItemDto create)
        {

            var Items = new Items
            {
               Name =create.Name,
               Unit =create.Unit,
               ProductPrice =create.ProductPrice,
               ProductionDate =create.ProductionDate,
               ExpirationDate =create.ExpirationDate,
            };
            await _reposetory.AddAsync(Items);
            await _Context.SaveChangesAsync();
            return Items.Id;
        }

        public async Task<bool> DeleteItemsAsync(int Id)
        {
            var Data = await _reposetory.GetAsync(Id);
            if (Data == null)return false;
            await _reposetory.DeleteAssync(Data);
            await _Context.SaveChangesAsync();
            return true;

        }

        public async Task<IEnumerable<ShowItemsDtos>> FilteringData(ShowAllItemsWithFilteringDataDto filter)
        {
            return await _reposetory.FilteringData(filter);
        }

        public async Task<IEnumerable<Items>> GetAllItemsAsync()
        {
            return await _reposetory.GetAllAsync();
        }

        public async Task<Items> GetDetilstemsByIdAsync(int Id)
        {
            return await _reposetory.GetDetilstemsByIdAsync(Id);

        }

        public async Task<Items> GetDetilstemsByNameServces(string Name)
        {
            return await _reposetory.GetDetilstemsByNameAsync(Name);
        }

        public async Task<bool> UpdateItemsAsync(int Id, UpdateStockItemDto update)
        {
            var Data = await _reposetory.GetAsync(Id);
            if (Data == null)return false;

            Data.Name = update.Name;
            Data.Unit = update.Unit.Value;
            Data.ProductPrice = update.ProductPrice.Value;
            Data.ExpirationDate = update.ExpirationDate.Value;
            Data.ProductionDate =update.ProductionDate.Value;

            await _reposetory.UpdateAsync(Data);
            await _Context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUnitOfItems(int Id,UpdateUnitOfItems items)
        {

            items.ItemId = Id;
            var data = await _reposetory.GetAsync(items.ItemId);
            
            if (data == null)
            { return false; }
            if (data.Unit < items.Unit)
            { return false; }
            else
            {
                var result = data.Unit - items.Unit;

                data.Unit = result;
                await _reposetory.UpdateAsync(data);
                await _Context.SaveChangesAsync();
                return true;
            }
        }

      
    }
}
