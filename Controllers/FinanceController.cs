using DentalFlow.Data;
using DentalFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class FinanceController(DentalFlowContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.WorkOrders.Include(x => x.Payments).OrderByDescending(x => x.Id).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPayment(int workOrderId, decimal amount)
    {
        var order = await db.WorkOrders.Include(x => x.Payments).FirstOrDefaultAsync(x => x.Id == workOrderId);
        if (order is null || amount <= 0 || amount > order.Balance)
        { TempData["Error"] = "El abono debe ser mayor que cero y no superar el saldo pendiente."; return RedirectToAction(nameof(Index)); }
        db.Payments.Add(new Payment { WorkOrderId = workOrderId, Amount = amount, PaidAt = DateTime.Now });
        await db.SaveChangesAsync(); TempData["Message"] = "Abono registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
