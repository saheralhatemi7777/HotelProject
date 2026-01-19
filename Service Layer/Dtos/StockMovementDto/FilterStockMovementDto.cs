using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.StockMovementDto
{
    public class FilterStockMovementDto
    {
        public string ItemName { get; set; } = string.Empty;
        public int? Quantity { get; set; }
        public DateTime Date { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
