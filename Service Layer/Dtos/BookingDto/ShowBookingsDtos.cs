using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.BookingDto
{
    public class ShowBookingsDtos
    {
        public int BookingId { get; set; }

        public Guid RoomId { get; set; }
        public int? RoomNumber { get; set; }
        public int Price { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? balance { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int StayDuration { get; set; }
        public string Description { get; set; } =string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
}
