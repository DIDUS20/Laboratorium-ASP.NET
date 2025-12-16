using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using laboratorium_5.Models;

namespace Data.Entities
{
    [Table("photos")]
    public class PhotoEntity
    {
        public int Id { get; set; }

        public int AuthorId { get; set; }
        

        public DateTime Created { get; set; }


        [Required]
        [Display(Name = "Opis")]
        public string Description { get; set; }


        [Required]
        [Display(Name = "Autor")] 
        public AuthorEntity Author { get; set; }


        [Required]
        [Display(Name = "Aparat")]
        public string Camera { get; set; }


        [Required]
        [Display(Name = "Kategoria")]
        public PhotoCategory Category { get; set; }

        [Required]
        [Display(Name = "Format")]
        public string Format { get; set; }

        [Required]
        [Display(Name = "Rozdzielczość")]
        public string Resolution { get; set; }

    }
}
