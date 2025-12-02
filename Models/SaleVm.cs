using System.ComponentModel.DataAnnotations;

namespace Superstore.Models
{
    public class SaleVm
    {
        public int SalesId { get; set; }
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime SaleDate { get; set; }
        [Display(Name = "Quantity")]
        [Required]
        public int SaleQuantity { get; set; }
        [Display(Name = "Price")]
        [Required]
        public double SalePrice { get; set; }
        public int ProductId { get; set; }
        [Display(Name = "Product")]

        public string ProductName { get; set; }
        public int CustomerId { get; set; }
        [Display(Name = "Customer")]

        public string CustomerName { get; set; }
    }
}
