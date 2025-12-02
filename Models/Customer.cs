using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Superstore.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required]
        [Display(Name = "Name")]

        public string CustomerName { get; set; }
        [Required]
       
        public string? Address { get; set; }
        [Required]
       
        public string? City { get; set; }
        [Required]
     
        [Display(Name = "Telephone")]

        public string? PhoneNumber { get; set; }
        [Required]
     
        public string? Email { get; set; }
        [ValidateNever]
        
        public ICollection<Sales> Sales { get; set; }
    }
}