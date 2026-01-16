namespace UserRoleManagementApi.Models;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    //Collection of join records between this role and many users.
    public  virtual required ICollection<User> Users { get; set; } }
