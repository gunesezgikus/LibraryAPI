using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs
{
    public record CreateCopyDto(int BookId);
    public record ShowCopyDto(int Id, int BookId, ShowBookDto Book);
}