using System.ComponentModel.DataAnnotations;

namespace DentalFlow.Models;

public class Payment
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    [Range(0.01, 999999999)] public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.Now;
    public WorkOrder? WorkOrder { get; set; }
}
