using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required(ErrorMessage ="Please enter the Product name")]
        [Display(Name = "Product")]
        public string ProductName { get; set; }
        
        [Display(Name = "Category")]


        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }
        [Required]
        [Display(Name = "Price(#)")]
        [Range(1.0, double.MaxValue, ErrorMessage = "Price cannot be 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [ValidateNever]
        public ICollection<ProductCategory>? productCategories { get; set; }
        [ValidateNever]
        public ICollection<ProductSupplier>? productSuppliers { get; set; }
        [ValidateNever]
        public ICollection<Order> orders { get; set; }
        [ValidateNever]
        public ICollection<Sales> Sales { get; set; }
        [ValidateNever]
        public ICollection<Invent> invents { get; set; }

    }
}