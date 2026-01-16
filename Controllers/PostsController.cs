using Microsoft.AspNetCore.Mvc;
using UserRoleManagementApi.Models;
using UserRoleManagementApi.Services.Interfaces;

namespace UserRoleManagementApi.Controllers
{
    // DTO for safely returning Post data to the client
    [ApiController]
    [Route("api/[controller]")]

    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        /*********************************/
        [HttpGet]
        public async Task<ActionResult<List<PostResponseDTO>>> GetAll()
        {
        var posts = await _postService.GetAllPosts();

        // Convert each Post to PostResponseDto : to send it to the client
        var postDtos = posts.Select(post => new PostResponseDTO
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            UserId = post.UserId,
            Username = post.User?.Username ?? "Unknown"
        }).ToList();

        return Ok(postDtos);//PostResponseDto
        }

        /*********************************/
        [HttpGet("{id}")]
        public async Task<ActionResult<PostResponseDTO>> Get(int id)
        {
            var post = await _postService.GetPostById(id);
            
            if (post == null)
                return NotFound();
            

            // Convert each Post to PostResponseDto
            var PostDto =  new PostResponseDTO
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                UserId = post.UserId,
                Username = post.User?.Username ?? "Unknown"
            };

            return Ok(PostDto);//PostResponseDto
        }

        /*********************************/
        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost([FromBody] PostCreateUpdateDTO dto)
        {
        var post = new Post
       {                   
        Title = dto.Title,
        Content = dto.Content,
        UserId = dto.UserId
        };

        var createdPost = await _postService.CreatePost(post);
        return CreatedAtAction(nameof(Get), new { id = createdPost.Id }, createdPost);
        }
            
        /*********************************/
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PostCreateUpdateDTO dto)
        {
            var existingPost = await _postService.GetPostById(id);
            if (existingPost == null)
                return NotFound();

            // Update properties
            existingPost.Title = dto.Title;
            existingPost.Content = dto.Content;
            existingPost.UserId = dto.UserId;

            try
            {
                await _postService.UpdatePost(existingPost);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        /*********************************/
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _postService.DeletePost(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
