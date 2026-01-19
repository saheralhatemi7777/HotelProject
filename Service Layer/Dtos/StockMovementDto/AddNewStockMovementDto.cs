using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.StockMovementDto
{
    public class AddNewStockMovementDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; } 
        public int Type { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public Guid UserId { get; set; }

    }
}
