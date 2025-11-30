using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryAPI.DTOs
{
    public record CreateAuthorDto(
        [property: JsonPropertyName("first_name")] [Required] string FirstName,
        [property: JsonPropertyName("last_name")] [Required] string LastName
    );

    public record ShowAuthorDto(
        int Id,
        [property: JsonPropertyName("first_name")] string FirstName,
        [property: JsonPropertyName("last_name")] string LastName
    );
}
