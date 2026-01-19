using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domen.Entitys
{
    public class Users
    {
        [Key]
        public Guid UsersId { get; set; }= Guid.NewGuid();
        public string Name { get; set; }
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }
        public string Address { get; set; }= string.Empty;
        public string PasswordHash { get; set; }
        public string UserImage { get; set; } = string.Empty;
        public int Salary { get; set; } = 0;
        public string Department { get; set; } =string.Empty;

        /// <summary>
        /// /RelashonShips
        /// </summary>
        public UserRole Role { get; set; }
        public List<Guest>? Guests { get; set; }
        public List<Booking>? bookings { get; set; }

        public List<Rooms>? Rooms { get; set; }

        public List<StockMovement> stocks { get; set; }

        public List<Items> Items { get; set; }


    }
}
