using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Invent
    {
        public int InventId { get; set; }
        [Display(Name ="Product")]
        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; }
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category? Category { get; set; }
        public int StockMin { get; set; }
        public int StockMax { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double DiscountPrice { get; set; }

    }
}