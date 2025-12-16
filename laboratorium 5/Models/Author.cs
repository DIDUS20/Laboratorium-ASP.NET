using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace laboratorium_5.Models
{
    public class Author
    {
        [HiddenInput]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Autor")]
        public string Name { get; set; }
    }
}
