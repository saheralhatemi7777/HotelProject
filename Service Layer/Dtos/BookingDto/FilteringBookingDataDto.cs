namespace Hotel.ServiceLayer.Dtos.BookingDto.FilteringDto
{
    public record FilteringBookingDataDto
    {

        public int? BookingId { get; set; }
        public Guid RoomId { get; set; }

        public int? RoomNumber { get; set; }

        public string? GuestName { get; set; }

        public string? UserName { get; set; }

        public DateTime BookingDate { get; set; } 
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public string? Status { get; set; }
        public string? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }

        public int? StayDuration { get; set; }

        public string? Description { get; set; }
    }
}
