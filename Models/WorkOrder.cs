using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DentalFlow.Models;

public class WorkOrder
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string PatientName { get; set; } = string.Empty;
    [Required, StringLength(120)] public string ClientName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string WorkType { get; set; } = string.Empty;
    [DataType(DataType.Date)] public DateTime ReceivedAt { get; set; } = DateTime.Today;
    [DataType(DataType.Date)] public DateTime DueAt { get; set; } = DateTime.Today.AddDays(7);
    [Range(0, 999999999)] public decimal Amount { get; set; }
    [Required] public string Status { get; set; } = "Recibido";
    [StringLength(1000)] public string? Notes { get; set; }
    public List<Payment> Payments { get; set; } = [];
    [NotMapped] public decimal PaidTotal => Payments.Sum(p => p.Amount);
    [NotMapped] public decimal Balance => Amount - PaidTotal;
}
