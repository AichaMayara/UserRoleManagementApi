// Received data from the client (POST/PUT)
namespace UserRoleManagementApi.Models;
public class RoleCreateUpdateDTO
{
    public string Name { get; set; } = string.Empty;
    public List<int> UserIds { get; set; } = new(); // Optional: assign users to this role
}
