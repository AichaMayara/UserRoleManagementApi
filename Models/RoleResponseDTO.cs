// Used to send data to the client (GET).
namespace UserRoleManagementApi.Models;

public class RoleResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> Usernames { get; set; } = new(); 
}
