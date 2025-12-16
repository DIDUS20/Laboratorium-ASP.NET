using Data.Entities;
using laboratorium_5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


public class Photo
{
    [HiddenInput]
    public int Id { get; set; }


    [ValidateNever]
    public DateTime Created { get; set; }


    [Required]
    [Display(Name = "Opis")]
    public string Description { get; set; }


    [Required]
    [Display(Name = "Autor")]
    public string AuthorName { get; set; }

    [Display(Name = "Author")]
    public int AuthorId { get; set; }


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