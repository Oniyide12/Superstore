using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        [Required]
        [Display(Name = "Name")]
        public string SupplierName { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required]
        public string? City { get; set; }
        [Required]
        public string? State { get; set; }
        [Required]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        [Required]
        public string? Email { get; set; }
        
        public ICollection<Order>? orders { get; set; }
       
        public ICollection<ProductSupplier>? productSuppliers { get; set; }

    }
}