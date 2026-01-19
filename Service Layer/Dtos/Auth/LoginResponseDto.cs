using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Dtos.Auth
{
    public class LoginResponseDto
    {
        
            public string Token { get; set; } = string.Empty;
            public Guid UserId { get; set; } = Guid.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        
    }
}
