using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domen.Entitys
{
    public class Rooms
    {

        [Key]
        public Guid RoomId { get; set; }

        public int RoomNumber { get; set; }
        public string RoomType { get; set; } = string.Empty;

        public string Floor { get; set; }= string.Empty;

        public string Features { get; set; }= string.Empty;

        public string imageRoom { get; set; } = string.Empty;

        public string RoomCapacity { get; set; } = string.Empty;

        public int PriceRoom { get; set; } 

        public string Status { get; set; } = string.Empty;

        [MaxLength(300)]
        public string Descreption { get; set; } =string.Empty;

        public Guid UserId {  get; set; }

        public Users users { get; set; }

        public List<Booking> Bookings { get; set; }
    }
}
