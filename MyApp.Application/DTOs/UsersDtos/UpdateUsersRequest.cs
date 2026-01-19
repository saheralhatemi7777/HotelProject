using Hotel.Domen.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.UsersDtos
{
    public class UpdateUsersRequest
    {
        public Guid UsersID { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? LastName { get; set; } 
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; } 
        public string Password { get; set; } = string.Empty;
        public UserRole RoleId { get; set; }
        public string UserImage { get; set; }=string.Empty;
        public int Salary { get; set; }
        public string Department { get; set; }=string.Empty;

    }
}
