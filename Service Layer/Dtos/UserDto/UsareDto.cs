using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.UserDto
{
    public class UsareDto
    {
        public record UsersDataDto
        {
            public Guid? UsersId { get; set; }
            public string? Name { get; set; }
            public string? LastName { get; set; }
            public string? Email { get; set; }

            public string? Phone { get; set; }
            public string? Address { get; set; }

            public string Password { get; set; } = string.Empty;

            public string Descreption { get; set; }= string.Empty;
            public string? Role { get; set; }
            public string? UserImage { get; set; }
            public int? Salary { get; set; }
            public string Department { get; set; } =string.Empty;

        }
    }
}
