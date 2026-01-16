// Used to send data to the client (GET).
namespace UserRoleManagementApi.Models;

public class PostResponseDTO
{     //Because we want to avoid null and give the string a default value: 
    // an empty string
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty; 
}
