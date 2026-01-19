using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.RoomDto
{
    public class RoomDto
    {
            public Guid roomId { get; set; }
            public int? RoomNumber { get; set; }
            public string RoomType { get; set; } = string.Empty;
            public string Floor { get; set; } = string.Empty;
            public string Features { get; set; } = string.Empty;
            public string ImageRoom { get; set; } = string.Empty;
            public string RoomCapacity { get; set; } = string.Empty;

            public string PriceRoom { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string Descreption { get; set; } = string.Empty;
            public string UserName { get; set; } = string.Empty;
    }


}
