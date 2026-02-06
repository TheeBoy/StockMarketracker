using System;
using System.ComponentModel.DataAnnotations;

namespace StockMarketTracker.Models
{
    public class Commodity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Symbol")]
        public string Symbol { get; set; }  // e.g., "GC=F" for Gold

        [Display(Name = "Commodity Name")]
        public string Name { get; set; }

        [Display(Name = "Price")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Change")]
        [DataType(DataType.Currency)]
        public decimal Change { get; set; }

        [Display(Name = "Change %")]
        public decimal ChangePercent { get; set; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }  // e.g., "per ounce", "per barrel"

        [Display(Name = "Last Updated")]
        [DataType(DataType.DateTime)]
        public DateTime LastUpdated { get; set; }
    }
}