using Hotel.Domen.Enum;
using System;

namespace Hotel.Application.DTOs.UsersDtos
{

    public class UsersDto
    {
        public Guid UsersId { get; set; }
        public string Name { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Address { get; set; }
        public string Password { get; set; }
        public UserRole RoleId { get; set; }
        public string? UserImage { get; set; }
        public int? Salary { get; set; }
        public string? Department { get; set; }

    }

}
