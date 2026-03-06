using Task_Management_API.Dtos.CommentDTO;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class CommentMapper
    {
        public static CommentDto ToCommentDto(this Comment comment)
        {

            return new CommentDto(comment.Id, comment.Content, comment.User?.Name, comment.CreatedAt);
        }
    }
}
