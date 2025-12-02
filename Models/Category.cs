using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required]
        [Display(Name = "Category")]
        public string CategoryName { get; set; }
        [ValidateNever]
        public ICollection<Product> Products { get; set; }
        [ValidateNever]
        public ICollection<ProductCategory> productCategories { get; set; }
        [ValidateNever]
        public ICollection<Invent> invents { get; set; }

    }
}
