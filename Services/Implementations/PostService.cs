using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Data;
using UserRoleManagementApi.Models;
using UserRoleManagementApi.Services.Interfaces;

namespace UserRoleManagementApi.Services.Implementations
{
    public class PostService : IPostService
    {
        private readonly ApplicationDbContext _context;//➡ This gives the class access to your dat➡ This gives the class access to your database (EF Core DB context)abase (EF Core DB context)

        public PostService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Post>> GetAllPosts()
        {
            return await _context.Posts
                .Include(p => p.User)  // Include user information
                .ToListAsync();
        }

        public async Task<Post?> GetPostById(int id)
        {
            return await _context.Posts
                .Include(p => p.User)  // Include user information
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Post> CreatePost(Post post)
        {
            // Validate user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == post.UserId);
            if (!userExists)
            {
                throw new ArgumentException("Invalid User ID");
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task UpdatePost(Post post)
        {
            var existingPost = await _context.Posts.FindAsync(post.Id);
            if (existingPost == null)
            {
                throw new KeyNotFoundException("Post not found");
            }

            // Update only mutable fields
            existingPost.Title = post.Title;
            existingPost.Content = post.Content;
            existingPost.UserId = post.UserId;
            
            await _context.SaveChangesAsync();
        }

        public async Task DeletePost(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
            // Consider throwing exception if post not found
            // else throw new KeyNotFoundException("Post not found");
        }
    }
}