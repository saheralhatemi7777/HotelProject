using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.StockMovementDto
{
    public class ShowStockMovementDto
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Type { get; set; } =string.Empty;
        public int Quantity { get; set; }
        public string Note { get; set; }=string.Empty;
        public DateTime Date { get; set; }
        public string UserName { get; set; } =string.Empty;

    }

}
