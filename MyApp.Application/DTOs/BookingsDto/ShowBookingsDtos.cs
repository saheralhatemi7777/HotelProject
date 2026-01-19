using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.BookingsDto
{
    public class ShowBookingsDtos
    {
        public int BookingId { get; set; }
        public Guid RoomId { get; set; }

        public int RoomNumber { get; set; }

        public int price { get; set; }
        public string GuestName { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public int? balance { get; set; }

        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public int StayDuration { get; set; }
        public string? Description { get; set; }
        public string UserName { get; set; }
    }

}
