using System.ComponentModel.DataAnnotations;
//Se aplica hashing a la contraseña antes de almacenarla.
// No se guarda texto plano por seguridad.
namespace DentalFlow.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Recepcionista"; // Administrador, Recepcionista, Técnico
    }
}