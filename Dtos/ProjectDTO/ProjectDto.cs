namespace Task_Management_API.Dtos.ProjectDTO
{
    public record ProjectDto(
     int Id,
     string? Name,
     string? Description,
     DateOnly CreatedDate
 // İleride buraya 'int MemberCount' veya 'int TaskCount' ekleyebiliriz
 );
}
