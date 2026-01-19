using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.Domen.Entitys
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public Guid RoomId { get; set; }
        public Rooms Room { get; set; }

        public Guid GuestId { get; set; }
        public Guest Guest { get; set; }

        public Guid UserId { get; set; }
        public Users  Users { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public DateTime CheckInDate { get; set; } = DateTime.UtcNow;
        public DateTime CheckOutDate { get; set; } = DateTime.UtcNow;
        public int? balance { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }

        public int StayDuration { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
