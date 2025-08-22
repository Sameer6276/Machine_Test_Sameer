
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Machine_Test.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(50)]
        public string CategoryName { get; set; }

        // Navigation Property
        [ValidateNever]
        public ICollection<Product> Products { get; set; }
    }
}
