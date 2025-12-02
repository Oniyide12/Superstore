using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Sales
    {
        public int SalesId { get; set; }
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime SaleDate { get; set; }= DateTime.Now;
        [Display(Name = "Quantity")]
        [Range(1.0,double.MaxValue,ErrorMessage ="Quantity cannot be 0")]
        [Required]
        public int SaleQuantity { get; set; }
        [Display(Name = "Price")]
        
        [Required]
        public double SalePrice { get; set; }
        
        [Display(Name = "Product")]

        public int ProductId { get; set; }
        [ValidateNever]
        public Product? Product { get; set; }
    
        [Display(Name = "Customer")]

        public int CustomerId { get; set; }
        [ValidateNever]
        public Customer? Customer { get; set; }

    }
}
