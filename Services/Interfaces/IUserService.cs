
using UserRoleManagementApi.Models;

namespace UserRoleManagementApi.Services.Interfaces

{
  public interface IUserService


  {
    Task<List<User>> GetAllUsers();///get
    Task<User?> GetUserById(int id);///get
    Task<User> CreateUser(User user);///post
    Task UpdateUser(User user);///put
    Task DeleteUser(int id);////delete


    Task<List<User>> GetAllUsersWithRoles();
    Task<User?> GetUserWithRoles(int id);
    Task<List<User>> GetAllUsersWithPosts();
    Task<User?> GetUserWithPosts(int id);
    Task AssignRoleToUser(int userId, int roleId);
    Task RemoveRoleFromUser(int userId, int roleId);

  }
}

//Why is this useful?

   //✅ You can change the logic later without touching other code.

    //✅ You can easily test your app using fake/mock services.

    //✅ Your project is clean and organized.