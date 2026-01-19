using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.ItemsDto
{
    public class UpdateStockItemDto
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Unit { get; set; }
        public int ProductPrice { get; set; }
        public DateTime ProductionDate { get; set; }

        public DateTime ExpirationDate { get; set; }
    }
}
