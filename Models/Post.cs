using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UserRoleManagementApi.Models;

public class Post
{
    public int Id { get; set; }
    public required string Title {get; set;} = null!;
    public string Content { get; set; } = null!;
    public int UserId { get; set; } 
      
   [Required] 
    public virtual User User { get; set; } = null!;// This allows us to navigate from a post to its creator (the User) very easy
}
