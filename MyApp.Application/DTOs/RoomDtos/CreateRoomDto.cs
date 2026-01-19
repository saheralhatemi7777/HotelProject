using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.RoomDtos
{
    public class CreateRoomDto
    {
        public Guid RoomId { get; set; }
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public string Floor { get; set; }
        public string Features { get; set; }
        public string ImageRoom { get; set; } =string.Empty;    
        public string RoomCapacity { get; set; }
        public int PriceRoom { get; set; }
        public string Status { get; set; }
        public string Descreption { get; set; }
        public Guid UserId { get; set; }
    }
}
