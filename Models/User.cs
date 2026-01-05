using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UId { get; set; }

        [Required, StringLength(255)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [StringLength(10)]
        public string? MobileNumber { get; set; }   //  nullable

        [StringLength(300)]
        public string? Address { get; set; }        //  nullable

        [StringLength(255)]
        public string? City { get; set; }           //  nullable

        [StringLength(255)]
        public string? State { get; set; }          // nullable

        [StringLength(6)]
        public string? ZipNumber { get; set; }      // nullable

        public bool HasPass { get; set; } = false;

        [StringLength(255)]
        public string? CreatedBy { get; set; }      // nullable

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;
    }
}
