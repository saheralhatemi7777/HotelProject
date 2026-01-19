using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.UsersDtos.FilteringDataDto
{
    public record FilterUsersData
    {
        public Guid? UsersId { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Role { get; set; }
        public string? UserImage { get; set; }
        public int? Salary { get; set; }
        public string? Department { get; set; }


    }
}
