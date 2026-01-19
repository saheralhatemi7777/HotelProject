using Hotel.Application.DTOs.AuthDto;
using System.Threading.Tasks;

namespace Wasfaty.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);

        Task<bool> EditPasswordAsync(RequestEditPasswordDto request);
    }
}
