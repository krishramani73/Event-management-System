using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    [Table("Feedbacks")]
    public class Feedback
    {
        [Key]
        public int FId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rate must be between 1 and 5")]
        public int Rate { get; set; }

        [MaxLength(255)]
        public string Msg { get; set; }

        [MaxLength(255)]
        public string CreatedBy { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;

        // Relation with Users
        public virtual User User { get; set; }
    }
}
