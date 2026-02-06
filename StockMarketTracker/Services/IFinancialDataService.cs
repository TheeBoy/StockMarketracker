using System.Collections.Generic;
using System.Threading.Tasks;
using StockMarketTracker.Models;

namespace StockMarketTracker.Services
{
    public interface IFinancialDataService
    {
        // Stock methods
        Task<Stock> GetStockQuoteAsync(string symbol);
        Task<List<Stock>> SearchStocksAsync(string query);
        Task<Stock> GetStockDetailsAsync(string symbol);

        // Currency methods
        Task<Currency> GetCurrencyRateAsync(string fromCurrency, string toCurrency);
        Task<Currency> GetCurrencyRateAsync(string pair);
        Task<List<Currency>> GetPopularCurrenciesAsync();

        // Commodity methods
        Task<Commodity> GetCommodityPriceAsync(string symbol);
        Task<List<Commodity>> GetPopularCommoditiesAsync();

        // General methods
        Task<List<object>> SearchAllAsync(string query);
    }
}