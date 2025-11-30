using System.Text.Json.Serialization;

namespace LibraryAPI.Models
{
    public class Copy
    {
        public int Id { get; set; }
        public int BookId { get; set; }

        [JsonIgnore]
        public Book Book { get; set; }
    }
}