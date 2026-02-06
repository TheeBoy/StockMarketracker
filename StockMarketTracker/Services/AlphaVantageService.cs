using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using StockMarketTracker.Models;

namespace StockMarketTracker.Services
{
    public class AlphaVantageService : IFinancialDataService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly IConfiguration _configuration;

        public AlphaVantageService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = configuration["ApiSettings:AlphaVantageApiKey"];
            _httpClient.BaseAddress = new Uri("https://www.alphavantage.co/");
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "StockMarketTracker/1.0");
        }

        public async Task<Stock> GetStockQuoteAsync(string symbol)
        {
            try
            {
                // Using TIME_SERIES_INTRADAY for more detailed data
                var response = await _httpClient.GetAsync(
                    $"query?function=TIME_SERIES_INTRADAY&symbol={symbol}&interval=5min&apikey={_apiKey}"
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(content);

                // Check for error message in API response
                if (jsonDoc.RootElement.TryGetProperty("Error Message", out var errorMessage))
                    return null;

                // Try to get the latest data
                if (jsonDoc.RootElement.TryGetProperty("Time Series (5min)", out var timeSeries))
                {
                    var firstEntry = timeSeries.EnumerateObject().FirstOrDefault();
                    if (firstEntry.Value.ValueKind == JsonValueKind.Object)
                    {
                        var data = firstEntry.Value;

                        // Get company overview for additional info
                        var overview = await GetStockOverviewAsync(symbol);

                        return new Stock
                        {
                            Symbol = symbol,
                            Name = overview?.Name ?? symbol,
                            Price = data.GetProperty("4. close").GetDecimal(),
                            Open = data.GetProperty("1. open").GetDecimal(),
                            High = data.GetProperty("2. high").GetDecimal(),
                            Low = data.GetProperty("3. low").GetDecimal(),
                            Volume = long.Parse(data.GetProperty("5. volume").GetString()),
                            LastUpdated = DateTime.Parse(firstEntry.Name)
                        };
                    }
                }

                // Fallback to GLOBAL_QUOTE
                return await GetGlobalQuoteAsync(symbol);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task<Stock> GetGlobalQuoteAsync(string symbol)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}"
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(content);

                if (jsonDoc.RootElement.TryGetProperty("Global Quote", out var quote))
                {
                    return new Stock
                    {
                        Symbol = quote.GetProperty("01. symbol").GetString(),
                        Price = quote.GetProperty("05. price").GetDecimal(),
                        Change = quote.GetProperty("09. change").GetDecimal(),
                        ChangePercent = decimal.Parse(
                            quote.GetProperty("10. change percent").GetString().Replace("%", "")
                        ),
                        High = quote.GetProperty("03. high").GetDecimal(),
                        Low = quote.GetProperty("04. low").GetDecimal(),
                        Open = quote.GetProperty("02. open").GetDecimal(),
                        PreviousClose = quote.GetProperty("08. previous close").GetDecimal(),
                        Volume = long.Parse(quote.GetProperty("06. volume").GetString()),
                        LastUpdated = DateTime.Now
                    };
                }
            }
            catch (Exception)
            {
                // Ignore and return null
            }

            return null;
        }

        private async Task<StockOverview> GetStockOverviewAsync(string symbol)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"query?function=OVERVIEW&symbol={symbol}&apikey={_apiKey}"
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<StockOverview>(content);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<Currency> GetCurrencyRateAsync(string fromCurrency, string toCurrency)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"query?function=CURRENCY_EXCHANGE_RATE&from_currency={fromCurrency}&to_currency={toCurrency}&apikey={_apiKey}"
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var content = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(content);

                if (jsonDoc.RootElement.TryGetProperty("Realtime Currency Exchange Rate", out var rateData))
                {
                    return new Currency
                    {
                        Code = $"{fromCurrency}/{toCurrency}",
                        FromCurrency = rateData.GetProperty("1. From_Currency Code").GetString(),
                        ToCurrency = rateData.GetProperty("3. To_Currency Code").GetString(),
                        ExchangeRate = decimal.Parse(rateData.GetProperty("5. Exchange Rate").GetString()),
                        LastUpdated = DateTime.Parse(rateData.GetProperty("6. Last Refreshed").GetString())
                    };
                }
            }
            catch (Exception)
            {
                // Return null if failed
            }

            return null;
        }

        public async Task<Currency> GetCurrencyRateAsync(string pair)
        {
            var parts = pair.Split('/');
            if (parts.Length == 2)
            {
                return await GetCurrencyRateAsync(parts[0].Trim(), parts[1].Trim());
            }
            return null;
        }

        // Implement other methods with sample data for now
        public Task<List<Stock>> SearchStocksAsync(string query)
        {
            // For demo, return a hardcoded list
            var stocks = new List<Stock>
            {
                new Stock { Symbol = "AAPL", Name = "Apple Inc.", Price = 175.25m },
                new Stock { Symbol = "MSFT", Name = "Microsoft Corporation", Price = 330.75m },
                new Stock { Symbol = "GOOGL", Name = "Alphabet Inc.", Price = 135.50m }
            };

            return Task.FromResult(stocks.Where(s =>
                s.Symbol.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList());
        }

        public Task<Stock> GetStockDetailsAsync(string symbol)
        {
            return GetStockQuoteAsync(symbol);
        }

        public Task<List<Currency>> GetPopularCurrenciesAsync()
        {
            var currencies = new List<Currency>
            {
                new Currency { Code = "EUR/USD", FromCurrency = "EUR", ToCurrency = "USD", ExchangeRate = 1.08m },
                new Currency { Code = "GBP/USD", FromCurrency = "GBP", ToCurrency = "USD", ExchangeRate = 1.26m },
                new Currency { Code = "USD/JPY", FromCurrency = "USD", ToCurrency = "JPY", ExchangeRate = 148.50m }
            };

            return Task.FromResult(currencies);
        }

        public Task<Commodity> GetCommodityPriceAsync(string symbol)
        {
            var commodities = new Dictionary<string, Commodity>
            {
                { "GC=F", new Commodity { Symbol = "GC=F", Name = "Gold", Price = 1950.75m, Unit = "per ounce" } },
                { "SI=F", new Commodity { Symbol = "SI=F", Name = "Silver", Price = 23.45m, Unit = "per ounce" } },
                { "CL=F", new Commodity { Symbol = "CL=F", Name = "Crude Oil", Price = 78.90m, Unit = "per barrel" } }
            };

            return Task.FromResult(commodities.ContainsKey(symbol) ? commodities[symbol] : null);
        }

        public Task<List<Commodity>> GetPopularCommoditiesAsync()
        {
            var commodities = new List<Commodity>
            {
                new Commodity { Symbol = "GC=F", Name = "Gold", Price = 1950.75m, Unit = "per ounce" },
                new Commodity { Symbol = "SI=F", Name = "Silver", Price = 23.45m, Unit = "per ounce" },
                new Commodity { Symbol = "CL=F", Name = "Crude Oil", Price = 78.90m, Unit = "per barrel" }
            };

            return Task.FromResult(commodities);
        }

        public async Task<List<object>> SearchAllAsync(string query)
        {
            var results = new List<object>();

            // Search stocks
            var stocks = await SearchStocksAsync(query);
            results.AddRange(stocks);

            // Search currencies (simple match)
            var currencies = await GetPopularCurrenciesAsync();
            var matchedCurrencies = currencies.Where(c =>
                c.Code.Contains(query, StringComparison.OrdinalIgnoreCase)
            );
            results.AddRange(matchedCurrencies);

            // Search commodities
            var commodities = await GetPopularCommoditiesAsync();
            var matchedCommodities = commodities.Where(c =>
                c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                c.Symbol.Contains(query, StringComparison.OrdinalIgnoreCase)
            );
            results.AddRange(matchedCommodities);

            return results;
        }

        // Helper class for stock overview
        private class StockOverview
        {
            public string Symbol { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Exchange { get; set; }
            public string Currency { get; set; }
            public string Country { get; set; }
            public string Sector { get; set; }
            public string Industry { get; set; }
            public decimal MarketCapitalization { get; set; }
            public decimal PERatio { get; set; }
            public decimal DividendYield { get; set; }
        }
    }
}