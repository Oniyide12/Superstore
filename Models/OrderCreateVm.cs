using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Superstore.Models
{
    public class OrderCreateVm
    {
        public Order Order { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Products { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Suppliers { get; set; }
    }
}
