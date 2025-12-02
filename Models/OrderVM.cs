using System.ComponentModel.DataAnnotations;

namespace Superstore.Models
{
    public class OrderVM
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        [Display(Name = "Product")]

        public string ProductName { get; set; }
        public int SupplierId { get; set; }
        [Display(Name = "Supplier")]

        public string SupplierName { get; set; }
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Display(Name = "Quantity")]
        [Required]
        public int OrderQuantity { get; set; }
        [Display(Name = "Status")]
        [Required]
        public string? OrderStatus { get; set; }
    }
}
