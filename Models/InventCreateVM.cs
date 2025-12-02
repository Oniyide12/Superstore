using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Superstore.Models
{
    public class InventCreateVM
    {
        public Invent Invent { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Products { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Categories { get; set; }
    }
}
