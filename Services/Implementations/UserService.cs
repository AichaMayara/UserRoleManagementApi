using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Data;
using UserRoleManagementApi.Models;
using UserRoleManagementApi.Services.Interfaces;

namespace UserRoleManagementApi.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users
                .Include(u => u.Roles)
                .Include(u => u.Posts)
                .ToListAsync();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> CreateUser(User user)
        {
            // Check for existing username or email
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
            {
                throw new InvalidOperationException("Username already exists");
            }

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                throw new InvalidOperationException("Email already registered");
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task UpdateUser(User user)
        {
            var existingUser = await _context.Users.FindAsync(user.Id);
            if (existingUser == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            // Prevent duplicate email
            if (await _context.Users.AnyAsync(u => 
                u.Id != user.Id && u.Email == user.Email))
            {
                throw new InvalidOperationException("Email already registered");
            }

            // Update only allowed fields
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return;

            // Clear relationships
            user.Roles.Clear();
            _context.Posts.RemoveRange(user.Posts);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        

        public async Task<List<User>> GetAllUsersWithRoles()
        {
            return await _context.Users
                .Include(u => u.Roles)
                .ToListAsync();
        }

        public async Task<User?> GetUserWithRoles(int id)
        {
            return await _context.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllUsersWithPosts()
        {
            return await _context.Users
                .Include(u => u.Posts)
                .ToListAsync();
        }

        public async Task<User?> GetUserWithPosts(int id)
        {
            return await _context.Users
                .Include(u => u.Posts)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task AssignRoleToUser(int userId, int roleId)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == userId);

            var role = await _context.Roles.FindAsync(roleId);
            
            if (user == null || role == null)
                throw new KeyNotFoundException("User or Role not found");

            if (user.Roles.Any(r => r.Id == roleId))
                throw new InvalidOperationException("User already has this role");

            user.Roles.Add(role);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRoleFromUser(int userId, int roleId)
        {
            var user = await _context.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new KeyNotFoundException("User not found");

            var role = user.Roles.FirstOrDefault(r => r.Id == roleId);
            if (role == null)
                throw new KeyNotFoundException("Role not assigned to user");

            user.Roles.Remove(role);
            await _context.SaveChangesAsync();
        }
    }
}