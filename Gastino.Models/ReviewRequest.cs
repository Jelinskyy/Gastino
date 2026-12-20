using System.ComponentModel.DataAnnotations;

namespace Gastino.Models;

public class ReviewRequest
{
    public string StationId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj autora recenzji.")]
    [StringLength(100, ErrorMessage = "Autor może mieć maksymalnie 100 znaków.")]
    public string Author { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Ocena musi mieścić się w zakresie od 1 do 5.")]
    public double Rating { get; set; } = 5;

    [Required(ErrorMessage = "Treść recenzji jest wymagana.")]
    [StringLength(1000, ErrorMessage = "Recenzja może mieć maksymalnie 1000 znaków.")]
    public string Comment { get; set; } = string.Empty;
}
