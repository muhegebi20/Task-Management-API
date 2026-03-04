using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using Task_Management_API.Data;
using Task_Management_API.Dtos.CommentDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Controllers
{
    [Route("api/tasks/{taskId}/comments")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetComments([FromRoute] int taskId)
        {
            var comments = await _commentService.GetCommentsAsync(taskId);
            return Ok(comments);
        }
        [HttpGet("{commentId}")]
        public async Task<IActionResult> GetCommentsById([FromRoute] int commentId, [FromRoute] int taskId)
        {
            var comment = await _commentService.GetCommentByIdAsyc(commentId, taskId);
            if (comment == null) return NotFound("Comment not found");
            return Ok(comment);
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment([FromRoute] int taskId, [FromBody] CreateCommentDto newComment)
        {
            if (newComment == null) return BadRequest("Comment can't be empty");
            var comment = await _commentService.CreateCommentAsync(taskId, newComment);
            if (comment == null) return BadRequest("User or Comment not found");
            return CreatedAtAction(nameof(GetCommentsById), new { taskId, commentId = comment.Id }, comment);
        }

        [HttpPut("{commentId}")]
        public async Task<IActionResult> UpdateComment([FromRoute] int commentId, [FromBody] CreateCommentDto commentDto)
        {
            if (commentDto == null) return BadRequest("Comment can't be empty");
            var comment = await _commentService.UpdateCommentAsync(commentId, commentDto);
            return CreatedAtAction(nameof(GetCommentsById), new { commentId = comment.Id }, comment);
        }
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment([FromRoute,] int commentId)
        {
            var existingComments = await _commentService.DeleteCommentAsync(commentId);
            if (!existingComments) return NotFound("Comment not found");
            return NoContent();
        }
    }
}
