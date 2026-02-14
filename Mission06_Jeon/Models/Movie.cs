using System.ComponentModel.DataAnnotations;
namespace Mission06_Jeon.Models;

// Represents a movie in Joel Hilton's collection.
// This model defines the structure of the Movies table in the SQLite database.
// Data annotations enforce validation rules for the Add Movie form.

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Required]
    public string Category { get; set; }

    [Required]
    public string Title { get; set; }

    [Required]
    public int Year { get; set; }

    [Required]
    public string Director { get; set; }

    [Required]
    public string Rating { get; set; }

    public bool Edited { get; set; }   // yes/no

    public string? LentTo { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }  // max 25 chars
}