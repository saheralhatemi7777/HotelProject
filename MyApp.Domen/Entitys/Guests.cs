using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Domen.Entitys
{
    public class Guest
    {
        [Key]
        public Guid GuestsId { get; set; }

        [MaxLength(200)]

        public string Name { get; set; }
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        [MaxLength(200)]
        public string Address { get; set; }
        public bool Gendar { get; set; }

        public int CountPersons { get; set; }

        public int IdentificationNumber { get; set; }

        public string IDType { get; set; }

        public Guid UserId { get; set; }

        public Users  Users { get; set; }
        public List<Booking> Bookings { get; set; }


    }
}
