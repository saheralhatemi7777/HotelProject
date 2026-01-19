using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.UsersDtos
{
    public class ShowUsersDto
    {
        public Guid UsersId { get; set; }
        public string Name { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string? UserImage { get; set; }
        public int Salary { get; set; }
        public string Department { get; set; }

    }
}
