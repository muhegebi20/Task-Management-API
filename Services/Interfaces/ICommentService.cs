using Task_Management_API.Dtos.CommentDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<CommentDto>> GetCommentsAsync(int taskId);
        Task<CommentDto> GetCommentByIdAsyc(int commentId, int taskId);
        Task<CommentDto> CreateCommentAsync(int taskId, CreateCommentDto commentDto);
        Task<CommentDto> UpdateCommentAsync(int commentId, CreateCommentDto commentDto);
        Task<bool> DeleteCommentAsync(int commentId);
    }
}
