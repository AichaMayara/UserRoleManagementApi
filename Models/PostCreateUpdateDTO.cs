// Received data from the client (POST/PUT)
namespace UserRoleManagementApi.Models;

public class PostCreateUpdateDTO

{   //Because we want to avoid null and give the string a default value: 
    // an empty string.

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int UserId { get; set; }
}