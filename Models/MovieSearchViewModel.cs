using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MovieBox.Models;

public class MovieSearchViewModel
{
    [Display(Name = "Titulli")]
    [StringLength(100, ErrorMessage = "Kërkimi i titullit nuk mund të jetë më i gjatë se 100 karaktere.")]
    public string? Title { get; set; }

    [Display(Name = "Zhanri")]
    [StringLength(50, ErrorMessage = "Kërkimi i zhanrit nuk mund të jetë më i gjatë se 50 karaktere.")]
    public string? Genre { get; set; }

    [Display(Name = "Statusi i shikimit")]
    [RegularExpression("^(all|watched|unwatched)?$", ErrorMessage = "Zgjidhni një status të vlefshëm të shikimit.")]
    public string? WatchedStatus { get; set; } = "all";

    [BindNever]
    public IReadOnlyList<Movie> Movies { get; set; } = Array.Empty<Movie>();
}
