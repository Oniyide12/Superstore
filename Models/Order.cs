using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        [Display(Name ="Product")]
        
        public int ProductId { get; set; }
        [ValidateNever]
     
        public Product? Product { get; set; }
        [Display(Name ="Supplier")]
       
        public int SupplierId { get; set; }
        [ValidateNever]
       
        
        public Supplier? Supplier { get; set; }
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }= DateTime.Now;
        [Display(Name = "Quantity")]
        [Range(1.0, double.MaxValue, ErrorMessage = "Quantity cannot be 0")]
        [Required]
        public int OrderQuantity { get; set; }
        [Display(Name = "Status")]
        [Required]
        public string? OrderStatus { get; set; }

    }
}