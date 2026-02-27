namespace Task_Management_API.Dtos.CommentDTO
{
    public record CommentDto(int Id, string Content, string Commentor, DateOnly CreatedDate);
}
