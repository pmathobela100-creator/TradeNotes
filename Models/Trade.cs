using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeNotes.Models
{
    public enum TradeType
    {
        Long,
        Short
    }

    public enum TradeOutcome
    {
        Win,
        Loss,
        BreakEven
    }

    public class Trade
    {
        [Key]
        public int Id { get; set; }

        // ==================== BASIC TRADE INFORMATION ====================
        [Required(ErrorMessage = "Symbol is required")]
        [Display(Name = "Symbol")]
        [StringLength(20, MinimumLength = 1)]
        public string Symbol { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Trade Type")]
        public TradeType Type { get; set; }

        [Required]
        [Display(Name = "Entry Price")]
        [Range(0.01, 1000000, ErrorMessage = "Entry price must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal EntryPrice { get; set; }

        [Display(Name = "Exit Price")]
        [Range(0, 1000000)]
        [DataType(DataType.Currency)]
        public decimal ExitPrice { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Quantity must be greater than 0")]
        public decimal Quantity { get; set; }

        [Required]
        [Display(Name = "Entry Date")]
        [DataType(DataType.DateTime)]
        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Display(Name = "Exit Date")]
        [DataType(DataType.DateTime)]
        public DateTime? ExitDate { get; set; }
        // ==================== TRADING PSYCHOLOGY ====================

        [Display(Name = "Emotional State")]
        [StringLength(50)]
        public string? EmotionalState { get; set; }

        [Display(Name = "Impulse Control")]
        [StringLength(50)]
        public string? ImpulseControl { get; set; }

        [Display(Name = "Risk Tolerance")]
        [StringLength(50)]
        public string? RiskTolerance { get; set; }

        [Display(Name = "Journaled Trade")]
        public bool JournaledTrade { get; set; }

        [Display(Name = "Reviewed Rules")]
        public bool ReviewedRules { get; set; }

        [Display(Name = "Took Breaks")]
        public bool TookBreaks { get; set; }
        // ==================== RISK MANAGEMENT ====================
        [Display(Name = "Stop Loss")]
        [DataType(DataType.Currency)]
        public decimal? StopLoss { get; set; }

        [Display(Name = "Take Profit")]
        [DataType(DataType.Currency)]
        public decimal? TakeProfit { get; set; }

        [DataType(DataType.Currency)]
        [Range(0, 10000)]
        public decimal Commission { get; set; }

        [Display(Name = "Trade Setup")]
        [StringLength(100)]
        public string? Setup { get; set; }

        [Display(Name = "Strategy Used")]
        [StringLength(200)]
        public string? Strategy { get; set; }

        // ==================== ACCOUNT & SESSION ====================
        [Display(Name = "Account Type")]
        [StringLength(50)]
        public string? AccountType { get; set; }

        [Display(Name = "Prop Firm Name")]
        [StringLength(100)]
        public string? PropFirmName { get; set; }

        [Display(Name = "Market Session")]
        [StringLength(50)]
        public string? MarketSession { get; set; }

        [Display(Name = "Trading Platform")]
        [StringLength(50)]
        public string? Platform { get; set; }

        [Display(Name = "Risk Percentage")]
        [Range(0, 100)]
        public decimal? RiskPercent { get; set; }

        [Display(Name = "Pre-Trade Notes")]
        public string? PreTradeNotes { get; set; }

        // ==================== ORDER EXECUTION ====================
        [Display(Name = "Entry Order Type")]
        [StringLength(50)]
        public string? EntryOrderType { get; set; } = "Market";

        [Display(Name = "Limit Price")]
        [DataType(DataType.Currency)]
        public decimal? LimitPrice { get; set; }

        [Display(Name = "Stop Price")]
        [DataType(DataType.Currency)]
        public decimal? StopPrice { get; set; }

        [Display(Name = "Exit Order Type")]
        [StringLength(50)]
        public string? ExitOrderType { get; set; } = "Market";

        [Display(Name = "Slippage")]
        public decimal? Slippage { get; set; }

        [Display(Name = "Fill Quality")]
        [StringLength(50)]
        public string? FillQuality { get; set; }

        // ==================== TRADING PSYCHOLOGY ====================
        [Display(Name = "Discipline Score")]
        [Range(0, 10)]
        public int DisciplineScore { get; set; } = 5;

        [Display(Name = "Confidence Level")]
        [Range(0, 10)]
        public int ConfidenceLevel { get; set; } = 5;

        [Display(Name = "Stress Level")]
        [Range(0, 10)]
        public int StressLevel { get; set; } = 5;

        [Display(Name = "Sleep Quality")]
        [StringLength(20)]
        public string? SleepQuality { get; set; }

        [Display(Name = "Pre-Trade Meal")]
        [StringLength(50)]
        public string? PreTradeMeal { get; set; }

        // ==================== REFLECTION & NOTES ====================
        [Display(Name = "Mistakes Made")]
        public string? Mistakes { get; set; }

        [Display(Name = "Lessons Learned")]
        public string? LessonsLearned { get; set; }

        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        // ==================== SYSTEM FIELDS ====================
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // ==================== NAVIGATION PROPERTIES ====================
        public virtual ICollection<ChartImage> Charts { get; set; } = new List<ChartImage>();

        // ==================== COMPUTED PROPERTIES ====================
        [NotMapped]
        [Display(Name = "Profit/Loss")]
        public decimal ProfitLoss
        {
            get
            {
                if (ExitPrice == 0 || ExitDate == null) return 0;
                var rawPnL = (ExitPrice - EntryPrice) * Quantity * (Type == TradeType.Long ? 1 : -1);
                return rawPnL - Commission;
            }
        }

        [NotMapped]
        [Display(Name = "P&L %")]
        public decimal ProfitLossPercentage
        {
            get
            {
                if (EntryPrice == 0 || ExitPrice == 0) return 0;
                var rawPercentage = ((ExitPrice - EntryPrice) / EntryPrice) * 100 * (Type == TradeType.Long ? 1 : -1);
                return rawPercentage;
            }
        }

        [NotMapped]
        public TradeOutcome Outcome
        {
            get
            {
                if (ExitPrice == 0 || ExitDate == null) return TradeOutcome.BreakEven;
                if (ProfitLoss > 0) return TradeOutcome.Win;
                if (ProfitLoss < 0) return TradeOutcome.Loss;
                return TradeOutcome.BreakEven;
            }
        }

        [NotMapped]
        public bool IsClosed => ExitDate.HasValue && ExitPrice > 0;
    }
}