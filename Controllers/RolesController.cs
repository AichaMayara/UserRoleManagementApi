using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Data;
using UserRoleManagementApi.Models;

namespace UserRoleManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        /*********************************/
        // GET: api/Roles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleResponseDTO>>> GetRoles()
        {
            var roles = await _context.Roles.Include(r => r.Users).ToListAsync();

            var roleDtos = roles.Select(r => new RoleResponseDTO
            {
                Id = r.Id,
                Name = r.Name,
                Usernames = r.Users.Select(u => u.Username).ToList()
            }).ToList();

            return Ok(roleDtos);
        }
        
        /*********************************/
        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoleResponseDTO>> GetRole(int id)
        {
            var role = await _context.Roles.Include(r => r.Users)
                                           .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return NotFound();

            var dto = new RoleResponseDTO
            {
                Id = role.Id,
                Name = role.Name,
                Usernames = role.Users.Select(u => u.Username).ToList()
            };

            return Ok(dto);
        }
        
        /*********************************/
        // POST: api/Roles
        [HttpPost]
        public async Task<ActionResult<RoleResponseDTO>> CreateRole([FromBody] RoleCreateUpdateDTO dto)
        {
            // Find users based on the provided UserIds
            var users = await _context.Users
                                    .Where(u => dto.UserIds.Contains(u.Id))
                                    .ToListAsync();

            // Create a new Role entity
            var role = new Role
            {
                Name = dto.Name,
                Users = users
            };

            // Add and save to the database
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            // Create a response DTO to return
            var roleResponseDto = new RoleResponseDTO
            {
                Id = role.Id,
                Name = role.Name,
                Usernames = users.Select(u => u.Username).ToList()
            };

            // Return 201 Created with the new role
            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, roleResponseDto);
        }

        /*********************************/
        // PUT: api/Roles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleCreateUpdateDTO dto)
        {
            // Get the existing role
            var existingRole = await _context.Roles.Include(r => r.Users)
                                                .FirstOrDefaultAsync(r => r.Id == id);

            if (existingRole == null)
                return NotFound();

            // Get the new list of users
            var users = await _context.Users
                                    .Where(u => dto.UserIds.Contains(u.Id))
                                    .ToListAsync();

            // Update the role
            existingRole.Name = dto.Name;
            existingRole.Users = users;

            // Save changes
            await _context.SaveChangesAsync();

            return NoContent(); // 204 - success with no body
        }

        
        /*********************************/
        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
                return NotFound();

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
