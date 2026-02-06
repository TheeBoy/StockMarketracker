using System;
using System.ComponentModel.DataAnnotations;

namespace StockMarketTracker.Models
{
    public class Currency
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Currency Pair")]
        public string Code { get; set; }  // e.g., "EUR/USD"

        [Display(Name = "From Currency")]
        public string FromCurrency { get; set; }

        [Display(Name = "To Currency")]
        public string ToCurrency { get; set; }

        [Display(Name = "Exchange Rate")]
        public decimal ExchangeRate { get; set; }

        [Display(Name = "Change")]
        public decimal Change { get; set; }

        [Display(Name = "Change %")]
        public decimal ChangePercent { get; set; }

        [Display(Name = "Bid Price")]
        public decimal Bid { get; set; }

        [Display(Name = "Ask Price")]
        public decimal Ask { get; set; }

        [Display(Name = "Last Updated")]
        [DataType(DataType.DateTime)]
        public DateTime LastUpdated { get; set; }
    }
}