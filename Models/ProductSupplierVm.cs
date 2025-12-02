using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Superstore.Models
{
    public class ProductSupplierVm
    {
        public ProductSupplier ProductSupplier { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Suppliers { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Products { get; set; }
    }
}
