using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Superstore.Models
{
    public class SaleCreateVm
    {
        
        public Sales Sales { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Products { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Customer { get; set; }
    }
}
