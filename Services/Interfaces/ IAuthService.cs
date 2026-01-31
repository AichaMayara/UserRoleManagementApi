using System.Threading.Tasks;
using UserRoleManagementApi.Models;

namespace UserRoleManagementApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);  
        Task<string?> LoginAsync(LoginDto dto);        
        // Also added Async suffix to match implementation
    }
}