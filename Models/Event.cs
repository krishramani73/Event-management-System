using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    public class Event
    {
        [Key]
        public int EId { get; set; }

        [Required, StringLength(255)]
        public string EventName { get; set; }

        [Required, StringLength(255)]
        public string EventPlace { get; set; }

        // Admin types this directly (Concert / Speaker)
        [Required, StringLength(255)]
        public string EventType { get; set; }

        // Tier People
        public int Tier1People { get; set; } = 500;
        public int Tier2People { get; set; } = 400;
        public int Tier3People { get; set; } = 400;
        public int Tier4People { get; set; } = 200;
        public int Tier5People { get; set; } = 100;

        // Tier Prices
        [Column(TypeName = "decimal(10,2)")]
        public decimal Tier1Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Tier2Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Tier3Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Tier4Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Tier5Price { get; set; }

        // Date & Time
        [Required, DataType(DataType.Time)]
        public TimeSpan EventTime { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [StringLength(255)]
        public string EventMainHost { get; set; }

        [StringLength(255)]
        public string CreatedBy { get; set; } = "Admin";

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool Active { get; set; } = true;
    }
}
