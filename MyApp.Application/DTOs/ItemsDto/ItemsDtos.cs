using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.ItemsDto
{
    public class ItemsDtos
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public int ProductPrice { get; set; }
        public DateTime ProductionDate { get; set; }

        public DateTime ExpirationDate { get; set; }
    }
    
    public class UpdateUnitOfItems
    {
        public int ItemId { get; set; }
        public int Unit { get; set; }
    }
}
