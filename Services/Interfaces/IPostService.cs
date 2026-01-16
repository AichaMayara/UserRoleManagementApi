using UserRoleManagementApi.Models;
namespace UserRoleManagementApi.Services.Interfaces
{
    public interface IPostService
   {      
    Task<List<Post>> GetAllPosts();
    Task<Post?> GetPostById(int id);
    Task<Post> CreatePost(Post post);
    Task UpdatePost(Post post);
    Task DeletePost(int id);
}}


//Why is this useful?

   //✅ You can change the logic later without touching other code.

    //✅ You can easily test your app using fake/mock services.

    //✅ Your project is clean and organized.