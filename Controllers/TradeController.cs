using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using TradeNotes.Data;
using TradeNotes.Models;

namespace TradeNotes.Controllers
{
    public class TradeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TradeController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Trade/Dashboard
        public async Task<IActionResult> Dashboard(string searchString, string tradeType = "All", string outcome = "All")
        {
            var trades = _context.Trades
                .Include(t => t.Charts)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(searchString))
            {
                trades = trades.Where(t => t.Symbol.Contains(searchString) ||
                                           (t.Notes != null && t.Notes.Contains(searchString)));
            }

            if (tradeType != "All")
            {
                var type = Enum.Parse<TradeType>(tradeType);
                trades = trades.Where(t => t.Type == type);
            }

            var tradeList = await trades.OrderByDescending(t => t.EntryDate).ToListAsync();

            // Apply outcome filter (needs to be done in memory since Outcome is NotMapped)
            if (outcome != "All")
            {
                tradeList = outcome switch
                {
                    "Win" => tradeList.Where(t => t.Outcome == TradeOutcome.Win).ToList(),
                    "Loss" => tradeList.Where(t => t.Outcome == TradeOutcome.Loss).ToList(),
                    "BreakEven" => tradeList.Where(t => t.Outcome == TradeOutcome.BreakEven).ToList(),
                    _ => tradeList
                };
            }

            var closedTrades = tradeList.Where(t => t.IsClosed).ToList();

            var viewModel = new DashboardViewModel
            {
                RecentTrades = tradeList.Take(50),
                TotalTrades = tradeList.Count,
                OpenTrades = tradeList.Count(t => !t.IsClosed),
                ClosedTrades = closedTrades.Count,
                WinningTrades = closedTrades.Count(t => t.Outcome == TradeOutcome.Win),
                LosingTrades = closedTrades.Count(t => t.Outcome == TradeOutcome.Loss),
                TotalProfitLoss = closedTrades.Sum(t => t.ProfitLoss),
                WinRate = closedTrades.Any() ? (decimal)closedTrades.Count(t => t.Outcome == TradeOutcome.Win) / closedTrades.Count * 100 : 0,
                AverageProfit = closedTrades.Where(t => t.Outcome == TradeOutcome.Win).Any() ?
                               closedTrades.Where(t => t.Outcome == TradeOutcome.Win).Average(t => t.ProfitLoss) : 0,
                AverageLoss = closedTrades.Where(t => t.Outcome == TradeOutcome.Loss).Any() ?
                             closedTrades.Where(t => t.Outcome == TradeOutcome.Loss).Average(t => t.ProfitLoss) : 0,
                LargestWin = closedTrades.Where(t => t.Outcome == TradeOutcome.Win).Any() ?
                            closedTrades.Where(t => t.Outcome == TradeOutcome.Win).Max(t => t.ProfitLoss) : 0,
                LargestLoss = closedTrades.Where(t => t.Outcome == TradeOutcome.Loss).Any() ?
                             closedTrades.Where(t => t.Outcome == TradeOutcome.Loss).Min(t => t.ProfitLoss) : 0,
                ProfitFactor = closedTrades.Where(t => t.ProfitLoss > 0).Sum(t => t.ProfitLoss) != 0 ?
                              Math.Abs(closedTrades.Where(t => t.ProfitLoss > 0).Sum(t => t.ProfitLoss) /
                              (closedTrades.Where(t => t.ProfitLoss < 0).Sum(t => t.ProfitLoss) == 0 ? 1 :
                               closedTrades.Where(t => t.ProfitLoss < 0).Sum(t => t.ProfitLoss))) : 0,
                AverageRRR = closedTrades.Where(t => t.StopLoss.HasValue && t.TakeProfit.HasValue && t.EntryPrice > 0 && t.StopLoss != t.EntryPrice)
                             .Select(t => Math.Abs((t.TakeProfit.Value - t.EntryPrice) / (t.StopLoss.Value - t.EntryPrice)))
                             .DefaultIfEmpty(0)
                             .Average(),
                TradesBySymbol = tradeList.GroupBy(t => t.Symbol).ToDictionary(g => g.Key, g => g.Count()),
                PnLBySymbol = closedTrades.GroupBy(t => t.Symbol).ToDictionary(g => g.Key, g => g.Sum(t => t.ProfitLoss)),
                MonthlyPnL = closedTrades.Where(t => t.ExitDate.HasValue)
                             .GroupBy(t => new { t.ExitDate.Value.Year, t.ExitDate.Value.Month })
                             .ToDictionary(g => g.Key.Month, g => g.Sum(t => t.ProfitLoss))
            };

            ViewBag.SearchString = searchString;
            ViewBag.TradeType = tradeType;
            ViewBag.Outcome = outcome;

            return View(viewModel);
        }

        // GET: Trade/New
        public IActionResult New()
        {
            var trade = new Trade
            {
                EntryDate = DateTime.Now,
                DisciplineScore = 5,
                ConfidenceLevel = 5,
                StressLevel = 5
            };
            return View(trade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("Symbol,Type,EntryPrice,ExitPrice,Quantity,StopLoss,TakeProfit,Commission,DisciplineScore,ConfidenceLevel,StressLevel,SleepQuality,Setup,Strategy,Mistakes,LessonsLearned,Notes,AccountType,PropFirmName,MarketSession,Platform,RiskPercent,PreTradeNotes,EntryOrderType,LimitPrice,StopPrice,ExitOrderType,Slippage,FillQuality,PreTradeMeal")] Trade trade,
    string EntryDateOnly, string EntryTime, string ExitDateOnly, string ExitTime)
        {
            try
            {
                // Combine date and time for entry
                if (!string.IsNullOrEmpty(EntryDateOnly) && !string.IsNullOrEmpty(EntryTime))
                {
                    try
                    {
                        var entryDateTime = DateTime.Parse($"{EntryDateOnly} {EntryTime}");
                        trade.EntryDate = entryDateTime;
                    }
                    catch
                    {
                        trade.EntryDate = DateTime.Now;
                    }
                }
                else if (!string.IsNullOrEmpty(EntryDateOnly))
                {
                    try
                    {
                        trade.EntryDate = DateTime.Parse(EntryDateOnly);
                    }
                    catch
                    {
                        trade.EntryDate = DateTime.Now;
                    }
                }
                else
                {
                    trade.EntryDate = DateTime.Now;
                }

                // Combine date and time for exit
                if (!string.IsNullOrEmpty(ExitDateOnly) && !string.IsNullOrEmpty(ExitTime))
                {
                    try
                    {
                        var exitDateTime = DateTime.Parse($"{ExitDateOnly} {ExitTime}");
                        trade.ExitDate = exitDateTime;
                    }
                    catch
                    {
                        trade.ExitDate = null;
                    }
                }
                else if (!string.IsNullOrEmpty(ExitDateOnly))
                {
                    try
                    {
                        trade.ExitDate = DateTime.Parse(ExitDateOnly);
                    }
                    catch
                    {
                        trade.ExitDate = null;
                    }
                }

                // Remove validation for fields we're handling manually
                ModelState.Remove("EntryDate");
                ModelState.Remove("ExitDate");

                if (ModelState.IsValid)
                {
                    trade.CreatedAt = DateTime.Now;
                    trade.UpdatedAt = DateTime.Now;

                    _context.Add(trade);
                    await _context.SaveChangesAsync();

                    // Handle multiple chart uploads
                    await HandleMultipleChartUploads(trade.Id, Request.Form.Files);

                    TempData["Success"] = $"Trade for {trade.Symbol} created successfully!";
                    return RedirectToAction(nameof(Dashboard));
                }
                else
                {
                    // Collect validation errors for debugging
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    TempData["Error"] = $"Validation failed: {string.Join(", ", errors)}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating trade: {ex.Message}";
            }

            // If we got this far, something failed, redisplay form
            return View("New", trade);
        }

        private async Task HandleMultipleChartUploads(int tradeId, IFormFileCollection files)
        {
            var webRootPath = _webHostEnvironment.WebRootPath;
            var uploadsFolder = Path.Combine(webRootPath, "images", "charts");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var chartTypes = new Dictionary<string, ChartType>
            {
                { "pretrade", ChartType.PreTrade },
                { "entry", ChartType.Entry },
                { "exit", ChartType.Exit },
                { "highertf", ChartType.HigherTimeframe },
                { "analysis", ChartType.Analysis }
            };

            foreach (var chartType in chartTypes)
            {
                var filesForType = files.Where(f => f.Name.StartsWith(chartType.Key));
                int order = 0;

                foreach (var file in filesForType)
                {
                    if (file.Length > 0)
                    {
                        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        var chartImage = new ChartImage
                        {
                            TradeId = tradeId,
                            Type = chartType.Value,
                            ImagePath = $"/images/charts/{uniqueFileName}",
                            Title = $"Chart {order + 1}",
                            CreatedAt = DateTime.Now,
                            DisplayOrder = order
                        };

                        _context.ChartImages.Add(chartImage);
                        order++;
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        // GET: Trade/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trade = await _context.Trades.FindAsync(id);
            if (trade == null)
            {
                return NotFound();
            }

            return View(trade);
        }

        // POST: Trade/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Symbol,Type,EntryPrice,ExitPrice,Quantity,EntryDate,ExitDate,StopLoss,TakeProfit,Commission,DisciplineScore,ConfidenceLevel,StressLevel,SleepQuality,Setup,Strategy,Mistakes,LessonsLearned,Notes,AccountType,PropFirmName,MarketSession,Platform,RiskPercent,PreTradeNotes,EntryOrderType,LimitPrice,StopPrice,ExitOrderType,Slippage,FillQuality,PreTradeMeal,CreatedAt")] Trade trade)
        {
            if (id != trade.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    trade.UpdatedAt = DateTime.Now;
                    _context.Update(trade);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Trade for {trade.Symbol} updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TradeExists(trade.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Dashboard));
            }

            return View(trade);
        }

        // GET: Trade/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trade = await _context.Trades
                .Include(t => t.Charts)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (trade == null)
            {
                return NotFound();
            }

            return View(trade);
        }

        // POST: Trade/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trade = await _context.Trades
                .Include(t => t.Charts)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trade != null)
            {
                // Delete physical chart files
                foreach (var chart in trade.Charts)
                {
                    try
                    {
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, chart.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                    catch
                    {
                        // Continue even if file deletion fails
                    }
                }

                _context.Trades.Remove(trade);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Trade for {trade.Symbol} deleted successfully!";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // GET: Trade/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trade = await _context.Trades
                .Include(t => t.Charts)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (trade == null)
            {
                return NotFound();
            }

            ViewBag.Charts = trade.Charts.OrderBy(c => c.Type).ThenBy(c => c.DisplayOrder).ToList();
            ViewBag.CurrentPage = "dashboard";

            return View(trade);
        }

        // GET: Trade/GetNavStats
        [HttpGet]
        public async Task<IActionResult> GetNavStats()
        {
            var trades = await _context.Trades.ToListAsync();
            var closedTrades = trades.Where(t => t.IsClosed).ToList();

            var stats = new
            {
                totalTrades = trades.Count,
                winRate = closedTrades.Any() ? (decimal)closedTrades.Count(t => t.Outcome == TradeOutcome.Win) / closedTrades.Count * 100 : 0,
                totalPnL = closedTrades.Sum(t => t.ProfitLoss)
            };

            return Json(stats);
        }

        // GET: Trade/Settings
        public IActionResult Settings()
        {
            ViewBag.CurrentPage = "settings";
            return View();
        }

        private bool TradeExists(int id)
        {
            return _context.Trades.Any(e => e.Id == id);
        }
    }
}