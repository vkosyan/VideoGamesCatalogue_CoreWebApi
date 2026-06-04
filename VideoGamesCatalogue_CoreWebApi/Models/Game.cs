using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGamesCatalogue_CoreWebApi.Models
{
    public class Games
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GameId { get; set; }
        public required string Title { get; set; }
        public required string Developer { get; set; }
        public required string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Description { get; set; }
        public int PlatformId { get; set; }
        public Platforms? Platform { get; set; }
        public int GenreId { get; set; }
        public Genres? Genre { get; set; }
    }
}
