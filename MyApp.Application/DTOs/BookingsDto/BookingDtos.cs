using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.BookingsDto
{

    public class BookingDtos
    {
        public int BookingId { get; set; }
        public Guid RoomId { get; set; }
        public Guid GuestId { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; }
        public int? balance { get; set; }

        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public int StayDuration { get; set; }
        public string? Description { get; set; }
        public Guid UserId { get; set; }
    }
    public class UpdateBookingStatusDto
    {
        public int BokingId { get; set; }
        public string Status { get; set; }
    }

}
