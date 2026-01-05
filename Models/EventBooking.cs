using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    public class EventBooking
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        [ForeignKey("Event")]
        public int EId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UId { get; set; }

        [StringLength(255)]
        public string TierSelected { get; set; }

        public bool HasPass { get; set; } = false; // Default 0

        [Column(TypeName = "decimal(10,2)")]
        public decimal Pay { get; set; }

        public int Quantity { get; set; }

        // IMPORTANT: mark Total as computed so EF doesn’t try to insert/update it
        [Column(TypeName = "decimal(10,2)")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal Total { get; set; }

        [StringLength(255)]
        public string CreatedBy { get; set; } = Environment.UserName;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;

        // Navigation properties
        public virtual Event Event { get; set; }
        public virtual User User { get; set; }
    }
}
