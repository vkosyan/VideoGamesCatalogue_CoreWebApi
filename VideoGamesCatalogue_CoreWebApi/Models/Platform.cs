using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoGamesCatalogue_CoreWebApi.Models
{
    public class Platforms
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlatformId { get; set; }
        [Required]
        public required string PlatformName { get; set; }
        //public ICollection<Games>? Games { get; set; }
    }
}
