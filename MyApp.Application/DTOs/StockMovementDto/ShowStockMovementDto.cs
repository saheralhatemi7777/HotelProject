using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.InventoryDto
{
    public class ShowStockMovementDto
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Type { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.Now;
        public string UserName { get; set; } = string.Empty;
    }


}
