using Microsoft.AspNetCore.Mvc;
using UserRoleManagementApi.Models;
using UserRoleManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace UserRoleManagementApi.Controllers
{   [Authorize] 
    [ApiController]
    [Route("api/[controller]")]
      
         // 🔐 ALL endpoints require login  ,What this means

         //Now every endpoint inside requires a valid JWT token.

         //If someone calls API without token → ❌ 401 Unauthorized.

    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAll()
        {
            var users = await _userService.GetAllUsers();
            var userDtos = users.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Roles = u.Roles.Select(r => r.Name).ToList(),
                Posts = u.Posts.Select(p => new PostResponseDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Content = p.Content,
                    UserId = p.UserId
                }).ToList()
            }).ToList();

            return Ok(userDtos);
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> Get(int id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound();

            var dto = new UserResponseDTO
                {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Roles = user.Roles?.Select(r => r.Name).ToList() ?? new List<string>(),
                Posts = user.Posts?.Select(p => new PostResponseDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Content = p.Content,
                    UserId = p.UserId
                }).ToList() ?? new List<PostResponseDTO>()
                };

           

            return Ok(dto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Create(UserCreateUpdateDTO dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                Roles = new List<Role>(),
                Posts = new List<Post>()
            };

            var created = await _userService.CreateUser(user);

            var result = new UserResponseDTO
            {
                Id = created.Id,
                Username = created.Username,
                Email = created.Email,
                Roles = new List<string>(),
                Posts = new List<PostResponseDTO>()
            };

            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserCreateUpdateDTO dto)
        {
            var user = new User
            {
                Id = id,
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                Roles = new List<Role>(),
                Posts = new List<Post>()
            };

            try
            {
                await _userService.UpdateUser(user);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")] 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteUser(id);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{userId}/assign-role/{roleId}")]
        public async Task<IActionResult> AssignRole(int userId, int roleId)
        {
            try
            {
                await _userService.AssignRoleToUser(userId, roleId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("{userId}/remove-role/{roleId}")]
        public async Task<IActionResult> RemoveRole(int userId, int roleId)
        {
            try
            {
                await _userService.RemoveRoleFromUser(userId, roleId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpGet("with-roles")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllWithRoles()
        {
            var users = await _userService.GetAllUsersWithRoles();
            var userDtos = users.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Roles = u.Roles.Select(r => r.Name).ToList(),
                Posts = new List<PostResponseDTO>()
            }).ToList();

            return Ok(userDtos);
        }
        
        [HttpGet("{id}/with-roles")]
        public async Task<ActionResult<UserResponseDTO>> GetWithRoles(int id)
        {
            var user = await _userService.GetUserWithRoles(id);
            if (user == null) return NotFound();

            var dto = new UserResponseDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Roles = user.Roles.Select(r => r.Name).ToList(),
                Posts = new List<PostResponseDTO>()
            };

            return Ok(dto);
        }
        
        [HttpGet("with-posts")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllWithPosts()
        {
            var users = await _userService.GetAllUsersWithPosts();
            var userDtos = users.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Roles = new List<string>(),
                Posts = u.Posts.Select(p => new PostResponseDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Content = p.Content,
                    UserId = p.UserId
                }).ToList()
            }).ToList();

            return Ok(userDtos);
        }
        
        
        [HttpGet("{id}/with-posts")]
        public async Task<ActionResult<UserResponseDTO>> GetWithPosts(int id)
        {
            var user = await _userService.GetUserWithPosts(id);
            if (user == null) return NotFound();

            var dto = new UserResponseDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Roles = new List<string>(),
                Posts = user.Posts.Select(p => new PostResponseDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Content = p.Content,
                    UserId = p.UserId
                }).ToList()
            };

            return Ok(dto);
        }
    }
}
