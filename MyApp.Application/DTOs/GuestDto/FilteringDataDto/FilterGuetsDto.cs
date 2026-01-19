using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.GuestDto.FilteringDataDto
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
        public string? UserName { get; set; }
    }
}
