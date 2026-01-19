using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.BookingDto
{
    public class UpdateBookingDtos
    {
        public Guid RoomId { get; set; }
        public Guid GuestId { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime CheckInDate { get; set; }
        public int balance { get; set; } = 0;

        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }=string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int StayDuration { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid EmployeeId { get; set; } = Guid.Empty;
    }
    public class UpdateBookingStatusDto
    {
        public int BokingId { get; set; }
        public string Status { get; set; } = string.Empty;
    }

}
