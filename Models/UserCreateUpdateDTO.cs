// Received data from the client (POST/PUT)
namespace UserRoleManagementApi.Models;

public class UserCreateUpdateDTO
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!; // Needed in Create
}
