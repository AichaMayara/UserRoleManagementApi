using UserRoleManagementApi.Models;
namespace UserRoleManagementApi.Services.Interfaces
{
    public interface IRoleService
    {
        Task<List<Role>> GetAllRoles();
        Task<Role?> GetRoleById(int id);
        Task<Role> CreateRole(Role role);
        Task UpdateRole(Role role);
        Task DeleteRole(int id);

    }
}
//Why is this useful?

   //✅ You can change the logic later without touching other code.

    //✅ You can easily test your app using fake/mock services.

    //✅ Your project is clean and organized.