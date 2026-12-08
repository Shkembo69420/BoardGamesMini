using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchollLibraryMini.Web.Validation;

namespace SchollLibraryMini.Web.Models.BoardGames;

public class BoardGameCreateViewModel
{
    [Required(ErrorMessage = "Името е задължително.")]
    [StringLength(100, ErrorMessage = "Името може да бъде до 100 символа.")]
    [Display(Name = "Име на играта")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Минималният брой играчи трябва да е между 1 и 100.")]
    [Display(Name = "Минимален брой играчи")]
    public int MinPlayers { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "Максималният брой играчи трябва да е между 1 и 100.")]
    [ValidPlayerRange]
    [Display(Name = "Максимален брой играчи")]
    public int MaxPlayers { get; set; } = 4;

    [Required(ErrorMessage = "Описанието е задължително.")]
    [StringLength(1000, ErrorMessage = "Описанието може да бъде до 1000 символа.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Изберете категория.")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Изберете издател.")]
    [Display(Name = "Издател")]
    public int PublisherId { get; set; }

    [BindNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

    [BindNever]
    public IEnumerable<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
}
