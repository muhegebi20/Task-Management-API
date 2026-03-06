using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using Task_Management_API.Data;
using Task_Management_API.Dtos.CommentDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class CommentService : ICommentService
    {
        private readonly TaskContext _context;
        public CommentService(TaskContext context)
        {
            _context = context;
        }
        public async Task<CommentDto> CreateCommentAsync(int taskId, CreateCommentDto commentDto)
        {
            if (commentDto == null) return null;

            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists) return null;

            // 2. Yorumu yazan kullanıcı var mı?
            var user = await _context.Users.FindAsync(commentDto.UserId);
            if (user == null) return null;

            Comment comment = new()
            {
                Content = commentDto.Content,
                TaskItemId = taskId,
                UserId = commentDto.UserId,
                User = user
            };

            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            return comment.ToCommentDto() ;
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var existingComments = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (existingComments == null) return false;
            _context.Remove(existingComments);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CommentDto> GetCommentByIdAsyc(int commentId, int taskId)
        {
            var comment = await _context.Comments
                .Include(u => u.User)
                .FirstOrDefaultAsync(c => c.Id == commentId && c.TaskItemId == taskId);
            if (comment == null) return null;
            return comment.ToCommentDto();
        }

        public async Task<List<CommentDto>> GetCommentsAsync(int taskId)
        {
            var comments = await _context.Comments.Include(u => u.User).Where(t => t.TaskItemId == taskId).Select(c => c.ToCommentDto()).ToListAsync();
            return comments;
        }

        public async Task<CommentDto> UpdateCommentAsync(int commentId, CreateCommentDto commentDto)
        {
            if (commentDto == null) return null;
            var existingComment = await _context.Comments.Include(u=>u.User).FirstOrDefaultAsync(c => c.Id == commentId);
            if (existingComment == null) return null;
            existingComment.Content = commentDto.Content;
            await _context.SaveChangesAsync();
            return existingComment.ToCommentDto();
        }
    }
}
