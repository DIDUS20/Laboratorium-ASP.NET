using System.ComponentModel.DataAnnotations;

namespace laboratorium_5.Models
{
    public enum PhotoCategory
    {
        [Display(Name = "Prywatne")] Private = 1,
        [Display(Name = "Rodzinne")] Family = 2,
        [Display(Name = "Służbowe")] Work = 3,
        [Display(Name = "Inne")] Other = 4
    }
}
