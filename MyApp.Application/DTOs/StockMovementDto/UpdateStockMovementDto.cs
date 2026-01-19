using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.InventoryDto
{
    public class UpdateStockMovementDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public StockMovementType Type { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; }

        public DateTime Date { get; set; }
        public Guid UserId { get; set; }

    }
}
