using System.ComponentModel.DataAnnotations;
namespace Mission06_Jeon.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }  // FK to Categories table

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required]
    public bool Edited { get; set; }

    public string? LentTo { get; set; }

    [Required]
    public bool CopiedToPlex { get; set; }

    [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }
}