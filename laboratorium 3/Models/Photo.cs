using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace laboratorium_3.Models
{
    public class Photo
    {
        [HiddenInput]
        public int Id { get; set; }


        [Required(ErrorMessage = "Podaj datę i godzinę wykonania zdjęcia")]
        [DataType(DataType.DateTime)]
        public DateTime DateTime { get; set; }


        [Required(ErrorMessage = "Podaj opis zdjęcia")]
        [StringLength(200, ErrorMessage = "Opis max 200 znaków")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Podaj nazwę aparatu")]
        public string Camera { get; set; }


        [Required(ErrorMessage = "Podaj autora zdjęcia")]
        public string Author { get; set; }


        [Required(ErrorMessage = "Podaj rozdzielczość")]
        [RegularExpression(@"^\d+x\d+$", ErrorMessage = "Format np. 1920x1080")]
        public string Resolution { get; set; }


        [Required(ErrorMessage = "Podaj format pliku")]
        public string Format { get; set; }
    }
}
