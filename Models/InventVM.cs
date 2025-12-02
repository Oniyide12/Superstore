using System.ComponentModel.DataAnnotations;

namespace Superstore.Models
{
    public class InventVM
    {
        public int InventId { get; set; }
        public int ProductId { get; set; }
        [Display(Name ="Product")]
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        [Display(Name = "Category")]
        public string CategoryName { get; set; }
        [Display(Name = "Minimum")]
        public int StockMin { get; set; }
        [Display(Name = "Maximum")]
        public int StockMax { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        [Display(Name = "Discount Price")]
        public double DiscountPrice { get; set; }

    }
}
