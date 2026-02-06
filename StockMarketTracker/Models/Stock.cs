using System;
using System.ComponentModel.DataAnnotations;

namespace StockMarketTracker.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Symbol")]
        public string Symbol { get; set; }

        [Display(Name = "Company Name")]
        public string Name { get; set; }

        [Display(Name = "Current Price")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Change")]
        [DataType(DataType.Currency)]
        public decimal Change { get; set; }

        [Display(Name = "Change %")]
        public decimal ChangePercent { get; set; }

        [Display(Name = "Day High")]
        [DataType(DataType.Currency)]
        public decimal High { get; set; }

        [Display(Name = "Day Low")]
        [DataType(DataType.Currency)]
        public decimal Low { get; set; }

        [Display(Name = "Open Price")]
        [DataType(DataType.Currency)]
        public decimal Open { get; set; }

        [Display(Name = "Previous Close")]
        [DataType(DataType.Currency)]
        public decimal PreviousClose { get; set; }

        [Display(Name = "Volume")]
        public long Volume { get; set; }

        [Display(Name = "Market Cap")]
        public long MarketCap { get; set; }

        [Display(Name = "Currency")]
        public string Currency { get; set; } = "USD";

        [Display(Name = "Last Updated")]
        [DataType(DataType.DateTime)]
        public DateTime LastUpdated { get; set; }

        [Display(Name = "52 Week High")]
        [DataType(DataType.Currency)]
        public decimal Week52High { get; set; }

        [Display(Name = "52 Week Low")]
        [DataType(DataType.Currency)]
        public decimal Week52Low { get; set; }
    }
}