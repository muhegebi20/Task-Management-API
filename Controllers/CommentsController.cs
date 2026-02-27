using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using Task_Management_API.Data;
using Task_Management_API.Dtos.CommentDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;

namespace Task_Management_API.Controllers
{
    [Route("api/tasks/{taskId}/comments")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly TaskContext _context;
        public CommentsController(TaskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetComments([FromRoute] int taskId)
        {
            var comments = await _context.Comments.Include(u => u.User).Where(t=>t.TaskItemId==taskId).Select(c => c.ToCommentDto()).ToListAsync();
            return Ok(comments);
        }
        [HttpGet("{commentId}")]
        public async Task<IActionResult> GetCommentsById([FromRoute] int commentId, [FromRoute] int taskId)
        {
            var comment = await _context.Comments
                .Include(u => u.User)
                .FirstOrDefaultAsync(c=>c.Id == commentId && c.TaskItemId == taskId);
            if (comment == null) return NotFound("Comment not found");
            return Ok(comment.ToCommentDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment([FromRoute] int taskId, [FromBody] CreateCommentDto newComment)
        {
            if (newComment == null) return BadRequest("Comment can't be empty");

            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists) return NotFound("Task not found");

            // 2. Yorumu yazan kullanıcı var mı?
            var user = await _context.Users.FindAsync(newComment.UserId);
            if (user == null) return NotFound("User not found");

            Comment comment = new()
            {
                Content = newComment.Content,
                TaskItemId = taskId,
                UserId = newComment.UserId,
                User = user
            };

            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCommentsById), new { taskId, commentId = comment.Id }, comment.ToCommentDto());
        }

        [HttpPut("{commentId}")]
        public async Task<IActionResult> UpdateComment([FromRoute] int commentId, [FromBody] CreateCommentDto comment)
        {
            if (comment == null) return BadRequest("Comment can't be empty");
            var existingComment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (existingComment == null) return NotFound("Comment not found");
            existingComment.Content = comment.Content;
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCommentsById), new { commentId = existingComment.Id }, existingComment.ToCommentDto());
        }
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment([FromRoute,] int commentId)
        {
            var existingComments = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (existingComments == null) return NotFound("Comment not found");
            _context.Remove(existingComments);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
