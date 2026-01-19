using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.UserDto
{
    public class UpdateUserDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string UserImage { get; set; } = string.Empty;
        public int? Salary { get; set; } = 0;
        public string? Department { get; set; }

    }
}
