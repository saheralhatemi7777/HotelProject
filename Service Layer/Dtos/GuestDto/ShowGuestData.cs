using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.GuestDto
{
    public class ShowGuestDtos
    {
        public Guid GuestsId { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool Gendar {  get; set; }
        public int CountPersons { get; set; }
        public int IdentificationNumber { get; set; }
        public string IDType { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
    };

}
