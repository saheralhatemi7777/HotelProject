using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domen.Entitys
{
    public class Items
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public int ProductPrice { get; set; }
        public DateTime ProductionDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        // علاقة مع جدول الحركات
        public ICollection<StockMovement> StockMovements { get; set; }
    }

}
