using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class ProductCategory
    {
        
        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; }
        
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }

    }
}