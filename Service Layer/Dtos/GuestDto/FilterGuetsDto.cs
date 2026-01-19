using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.GuestDto
{
    public record FilterGuetsDto
    {
        public Guid GuestsId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool? Gendar { get; set; }
        public int? CountPersons { get; set; }
        public int? IdentificationNumber { get; set; }
        public string? IDType { get; set; }
        public string? EmployeeName { get; set; }
    }

}
