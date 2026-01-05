using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    public class Pass
    {
        [Key]
        public int PId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BuyDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CloseDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Discount { get; set; } = 20;

        [MaxLength(255)]
        public string CreatedBy { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;

        // Navigation Property (relation with Users)
        public User User { get; set; }
    }
}
