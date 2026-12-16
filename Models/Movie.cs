using System.ComponentModel.DataAnnotations;

namespace MovieBox.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Titulli")]
    [Required(ErrorMessage = "Titulli është i detyrueshëm.")]
    [StringLength(100, ErrorMessage = "Titulli nuk mund të jetë më i gjatë se 100 karaktere.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Zhanri")]
    [Required(ErrorMessage = "Zhanri është i detyrueshëm.")]
    [StringLength(50, ErrorMessage = "Zhanri nuk mund të jetë më i gjatë se 50 karaktere.")]
    public string Genre { get; set; } = string.Empty;

    [Display(Name = "Viti")]
    [Required(ErrorMessage = "Viti është i detyrueshëm.")]
    [Range(1900, 2026, ErrorMessage = "Viti duhet të jetë nga 1900 deri në 2026.")]
    public int Year { get; set; }

    [Display(Name = "E kam parë")]
    public bool IsWatched { get; set; } = false;

    [Display(Name = "Shënime")]
    [StringLength(300, ErrorMessage = "Shënimet nuk mund të jenë më të gjata se 300 karaktere.")]
    public string? Notes { get; set; }
}
