using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGamesCatalogue_CoreWebApi.Models
{
    [Table("Genres")]
    public class Genres
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenreId { get; set; }
        public required string GenreName { get; set; }
        //public ICollection<Games>? Games { get; set; }
    }
}
