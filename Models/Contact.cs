using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    public class Contact
    {
        [Key]
        public int CId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UId { get; set; }

        [Required]
        [StringLength(255)]
        public string Msg { get; set; }

        public string CreatedBy { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;

        // Navigation property
        public User User { get; set; }
    }
}
