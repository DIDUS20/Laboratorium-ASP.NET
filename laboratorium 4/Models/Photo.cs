using laboratorium_4.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


public class Photo
{
    [HiddenInput]
    public int Id { get; set; }


    [HiddenInput]
    public DateTime Created { get; set; }


    [Required]
    [Display(Name = "Opis")]
    public string Description { get; set; }


    [Required]
    [Display(Name = "Autor")]
    public string Author { get; set; }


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