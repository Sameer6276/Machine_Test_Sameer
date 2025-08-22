
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Machine_Test.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100)]
        public string ProductName { get; set; }

        // Foreign Key
        [Required]
        public int CategoryId { get; set; }

        // Navigation Property
        [ValidateNever]
        public Category Category { get; set; }
    }
}
