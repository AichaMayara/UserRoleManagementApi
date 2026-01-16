using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Data;
using UserRoleManagementApi.Models;
using UserRoleManagementApi.Services.Interfaces;

namespace UserRoleManagementApi.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly ApplicationDbContext _context;

        public RoleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllRoles()
        {
            return await _context.Roles
                .Include(r => r.Users)  // Include users relationship
                .ToListAsync();
        }

        public async Task<Role?> GetRoleById(int id)
        {
            return await _context.Roles
                .Include(r => r.Users)  // Include users
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Role> CreateRole(Role role)
        {
            // Check for existing role name
            if (await _context.Roles.AnyAsync(r => r.Name == role.Name))
            {
                throw new InvalidOperationException("Role name already exists");
            }

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task UpdateRole(Role role)
        {
            var existingRole = await _context.Roles.FindAsync(role.Id);
            if (existingRole == null)
            {
                throw new KeyNotFoundException("Role not found");
            }

            // Prevent duplicate name
            if (await _context.Roles.AnyAsync(r => r.Id != role.Id && r.Name == role.Name))
            {
                throw new InvalidOperationException("Role name already exists");
            }

            existingRole.Name = role.Name;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRole(int id)
        {
            var role = await _context.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null) return;

            if (role.Users.Any())
            {
                throw new InvalidOperationException("Cannot delete role assigned to users");
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
        }
    }
}