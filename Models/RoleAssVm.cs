using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Superstore.Areas.Identity.Data;

namespace Superstore.Models
{
    public class RoleAssVm
    {
        public string UserId { get; set; }
        public string RoleName { get; set; }
        [ValidateNever]
        public IEnumerable<ApplicationUser> Users { get; set; }
        [ValidateNever]
        public IEnumerable<IdentityRole> Roles { get; set; }
    }
}
