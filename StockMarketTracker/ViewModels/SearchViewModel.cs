using StockMarketTracker.Models;
using System.Collections.Generic;

namespace StockMarketTracker.ViewModels
{
    public class SearchViewModel
    {
        public string Query { get; set; }
        public string Type { get; set; } = "stock"; // stock, currency, commodity
        public List<Stock> Stocks { get; set; }
        public List<Currency> Currencies { get; set; }
        public List<Commodity> Commodities { get; set; }

        public SearchViewModel()
        {
            Stocks = new List<Stock>();
            Currencies = new List<Currency>();
            Commodities = new List<Commodity>();
        }
    }
}