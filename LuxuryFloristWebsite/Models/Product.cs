using System;
using System.ComponentModel.DataAnnotations;

namespace LuxuryFlorist.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public string Occasions { get; set; }
        public bool IsBestSeller { get; set; }
    }
}