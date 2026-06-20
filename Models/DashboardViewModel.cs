using System.Collections.Generic;

namespace TradeNotes.Models
{
    public class DashboardViewModel
    {
        public IEnumerable<Trade> RecentTrades { get; set; } = new List<Trade>();
        public int TotalTrades { get; set; }
        public int OpenTrades { get; set; }
        public int ClosedTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal TotalProfitLoss { get; set; }
        public decimal WinRate { get; set; }
        public decimal AverageProfit { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageRRR { get; set; }
        public Dictionary<string, int> TradesBySymbol { get; set; } = new();
        public Dictionary<string, decimal> PnLBySymbol { get; set; } = new();
        public Dictionary<int, decimal> MonthlyPnL { get; set; } = new();
    }
}