using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class ProductSupplier
    {
        [Required]
        [Display(Name = "Product")]

        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; }
        [Required]
        [Display(Name = "Supplier")]

        public int SupplierId { get; set; }
        [ValidateNever]
        public Supplier Supplier { get; set; }

    }
}