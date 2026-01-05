using System;
using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        [StringLength(255)]
        public string Username { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }

        [StringLength(255)]
        public string CreatedBy { get; set; } = "Admin";

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;
    }
}
