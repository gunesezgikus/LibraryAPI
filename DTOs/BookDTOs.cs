using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryAPI.DTOs
{
    public record CreateBookDto(
        [Required] string Title,
        [Range(0, int.MaxValue)] int Year,
        int AuthorId
    );

    public record ShowBookDto(
        int Id,
        string Title,
        int Year,
        ShowAuthorDto Author
    );
}