using System.ComponentModel.DataAnnotations;

namespace DentalFlow.Models;

public class Contact
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [Required] public string Type { get; set; } = "Odontólogo";
    [StringLength(30)] public string? Phone { get; set; }
    [EmailAddress, StringLength(120)] public string? Email { get; set; }
}
