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
        private readonly ICurrentUserService _currentUserService;
        public CommentService(TaskContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<CommentDto> CreateCommentAsync(int taskId, CreateCommentDto commentDto)
        {
            // protect commenting from random people. only ppl who are assigned tasks and admin
            if (commentDto == null) throw new Exception("Lutfen bos alanlari doldurunuz!");

            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists) throw new Exception("Bu task bulunamadi!");

            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            var user = await _context.Users.FindAsync(currentUserId);
            if (user == null) throw new Exception("Once giris yapiniz!");

            Comment comment = new()
            {
                Content = commentDto.Content,
                TaskItemId = taskId,
                UserId = currentUserId,
                User = user
            };

            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            return comment.ToCommentDto() ;
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            var existingComments = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.UserId == currentUserId);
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
            if (comment == null) throw new Exception("Yorum bulunamadi!");
            return comment.ToCommentDto();
        }

        public async Task<List<CommentDto>> GetCommentsAsync(int taskId)
        {
            var comments = await _context.Comments.Include(u => u.User).Where(t => t.TaskItemId == taskId).Select(c => c.ToCommentDto()).ToListAsync();
            return comments;
        }

        public async Task<CommentDto> UpdateCommentAsync(int commentId, CreateCommentDto commentDto)
        {
            if (commentDto == null) throw new Exception("Lutfen bos alanlari doldurunuz.");
            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            var existingComment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.UserId == currentUserId);
            if (existingComment == null) throw new Exception("Bu yorumu guncelleme yetkiniz yok");
            existingComment.Content = commentDto.Content;
            await _context.SaveChangesAsync();
            return existingComment.ToCommentDto();
        }
    }
}
