namespace UserRoleManagementApi.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;


    //Stores the user's hashed password ( Never store raw passwords!).
    //We'll add encryption (hashing) later in the authentication step.
    public string Password { get; set; } = null!;

    //Navigation property → A user can have many posts:lets you access a list of all posts created by this user.
    public   virtual required ICollection<Post> Posts { get; set; } 


   // Used for the many-to-many relation with roles (through the join table).
   //one user can have many roles, and one role can belong to many users.
   //we use an intermediate class UserRole (this is called a join table).
    public   virtual required ICollection<Role> Roles { get; set; } }
