using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using StockMarketTracker.Models;
using StockMarketTracker.Services;

namespace StockMarketTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IFinancialDataService _financialService;

        public HomeController(ILogger<HomeController> logger, IFinancialDataService financialService)
        {
            _logger = logger;
            _financialService = financialService;
        }

        public async Task<IActionResult> Index()
        {
            // Get popular stocks, currencies, commodities for dashboard
            var popularStocks = new List<Stock>
            {
                await _financialService.GetStockQuoteAsync("AAPL") ?? new Stock { Symbol = "AAPL", Name = "Apple Inc." },
                await _financialService.GetStockQuoteAsync("MSFT") ?? new Stock { Symbol = "MSFT", Name = "Microsoft" },
                await _financialService.GetStockQuoteAsync("GOOGL") ?? new Stock { Symbol = "GOOGL", Name = "Alphabet" },
                await _financialService.GetStockQuoteAsync("AMZN") ?? new Stock { Symbol = "AMZN", Name = "Amazon" }
            };

            var popularCurrencies = await _financialService.GetPopularCurrenciesAsync();
            var popularCommodities = await _financialService.GetPopularCommoditiesAsync();

            ViewData["PopularStocks"] = popularStocks.Where(s => s != null).ToList();
            ViewData["PopularCurrencies"] = popularCurrencies;
            ViewData["PopularCommodities"] = popularCommodities;

            return View();
        }

        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(string query, string type = "stock")
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ViewData["ErrorMessage"] = "Please enter a search term.";
                return View();
            }

            try
            {
                switch (type.ToLower())
                {
                    case "stock":
                        var stock = await _financialService.GetStockQuoteAsync(query.ToUpper());
                        if (stock != null)
                        {
                            return RedirectToAction("StockDetails", new { symbol = query.ToUpper() });
                        }
                        break;

                    case "currency":
                        var currency = await _financialService.GetCurrencyRateAsync(query.ToUpper());
                        if (currency != null)
                        {
                            return RedirectToAction("CurrencyDetails", new { pair = query.ToUpper() });
                        }
                        break;

                    case "commodity":
                        var commodity = await _financialService.GetCommodityPriceAsync(query.ToUpper());
                        if (commodity != null)
                        {
                            return RedirectToAction("CommodityDetails", new { symbol = query.ToUpper() });
                        }
                        break;

                    default:
                        // Try all types
                        var stockResult = await _financialService.GetStockQuoteAsync(query.ToUpper());
                        if (stockResult != null)
                        {
                            return RedirectToAction("StockDetails", new { symbol = query.ToUpper() });
                        }

                        var currencyResult = await _financialService.GetCurrencyRateAsync(query.ToUpper());
                        if (currencyResult != null)
                        {
                            return RedirectToAction("CurrencyDetails", new { pair = query.ToUpper() });
                        }

                        var commodityResult = await _financialService.GetCommodityPriceAsync(query.ToUpper());
                        if (commodityResult != null)
                        {
                            return RedirectToAction("CommodityDetails", new { symbol = query.ToUpper() });
                        }
                        break;
                }

                ViewData["ErrorMessage"] = $"No results found for '{query}' as a {type}.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for {Query}", query);
                ViewData["ErrorMessage"] = "An error occurred while searching. Please try again.";
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> StockDetails(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return RedirectToAction("Search");
            }

            try
            {
                var stock = await _financialService.GetStockQuoteAsync(symbol.ToUpper());
                if (stock == null)
                {
                    TempData["ErrorMessage"] = $"Stock '{symbol}' not found.";
                    return RedirectToAction("Search");
                }

                return View(stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock details for {Symbol}", symbol);
                TempData["ErrorMessage"] = "An error occurred while fetching stock details.";
                return RedirectToAction("Search");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CurrencyDetails(string pair)
        {
            if (string.IsNullOrWhiteSpace(pair))
            {
                return RedirectToAction("Search");
            }

            try
            {
                var currency = await _financialService.GetCurrencyRateAsync(pair.ToUpper());
                if (currency == null)
                {
                    TempData["ErrorMessage"] = $"Currency pair '{pair}' not found.";
                    return RedirectToAction("Search");
                }

                return View(currency);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting currency details for {Pair}", pair);
                TempData["ErrorMessage"] = "An error occurred while fetching currency details.";
                return RedirectToAction("Search");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CommodityDetails(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return RedirectToAction("Search");
            }

            try
            {
                var commodity = await _financialService.GetCommodityPriceAsync(symbol.ToUpper());
                if (commodity == null)
                {
                    TempData["ErrorMessage"] = $"Commodity '{symbol}' not found.";
                    return RedirectToAction("Search");
                }

                return View(commodity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting commodity details for {Symbol}", symbol);
                TempData["ErrorMessage"] = "An error occurred while fetching commodity details.";
                return RedirectToAction("Search");
            }
        }

        [HttpGet]
        public async Task<IActionResult> QuickSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new { success = false, message = "Please enter a search term." });
            }

            try
            {
                var results = await _financialService.SearchAllAsync(query);
                return Json(new { success = true, results = results });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in quick search for {Query}", query);
                return Json(new { success = false, message = "Search failed." });
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}