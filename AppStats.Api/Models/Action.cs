using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppStats.Api.Models
{
    public class Action
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Emri { get; set; } 

        [Required]
        public string Kategoria { get; set; } 

        [Required]
        public DateTime Koha { get; set; } 

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
