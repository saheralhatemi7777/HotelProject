using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.GuestDto
{
    public class GuestDtos
    {
        public Guid GuestsId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public bool Gendar { get; set; }

        public int CountPersons { get; set; }

        public int IdentificationNumber { get; set; }
        public string IDType { get; set; }
        public Guid UserId { get; set; }



    }
}
