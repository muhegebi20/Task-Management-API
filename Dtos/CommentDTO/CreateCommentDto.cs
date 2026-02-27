namespace Task_Management_API.Dtos.CommentDTO
{
    public record CreateCommentDto(string Content, int TaskItemId, int UserId);
}
