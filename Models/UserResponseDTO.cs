// Used to send data to the client (GET).

namespace UserRoleManagementApi.Models;

public class UserResponseDTO
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    
    public List<string> Roles { get; set; } = new();
    public List<PostResponseDTO> Posts { get; set; } = new(); // Titles & contents & Id of user's posts

}
