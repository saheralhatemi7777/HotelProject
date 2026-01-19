using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domen.Entitys
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ItemId { get; set; }     // FK
        public Items Item { get; set; }      // Navigation Property

        public StockMovementType Type { get; set; } // In / Out

        public int Quantity { get; set; }

        public DateTime Date { get; set; }

        public string Note { get; set; } = string.Empty;

        public Guid UserId { get; set; }

        public Users Users { get; set; } 
    }

}
