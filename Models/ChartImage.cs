using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeNotes.Models
{
    public enum ChartType
    {
        PreTrade,
        Entry,
        Exit,
        HigherTimeframe,
        Analysis,
        RiskManagement
    }

    public class ChartImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TradeId { get; set; }

        [Required]
        public ChartType Type { get; set; }

        [Required]
        [StringLength(500)]
        public string ImagePath { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? Timeframe { get; set; }

        public decimal? PriceAtCapture { get; set; }

        [StringLength(200)]
        public string? Indicators { get; set; }

        public string? Notes { get; set; }

        [ForeignKey("TradeId")]
        public virtual Trade? Trade { get; set; }
    }
}