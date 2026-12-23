
using System.ComponentModel.DataAnnotations;

namespace FreshMart.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        public string CustomerName { get; set; } = string.Empty;
    }
}
