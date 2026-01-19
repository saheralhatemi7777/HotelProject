using System;

namespace Hotel.Application.DTOs.RoomDtos
{

    public class RoomDtos
    {
        public Guid RoomId { get; set; }
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public string Floor { get; set; }
        public string Features { get; set; }
        public string ImageRoom { get; set; }
        public string RoomCapacity { get; set; }
        public int PriceRoom { get; set; }
        public string Status { get; set; }
        public string Descreption { get; set; }
        public Guid UserId { get; set; }
    }

   


    public class UpdateStatusDto
    {
        public Guid RoomId { get; set; }
        public string Status { get; set; }
    }
}
