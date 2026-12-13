using DentalFlow.Data;
using DentalFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class OrdersController(DentalFlowContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.WorkOrders.Include(x => x.Payments).OrderByDescending(x => x.Id).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkOrder order, decimal initialPayment)
    {
        if (order.DueAt.Date < order.ReceivedAt.Date) ModelState.AddModelError(nameof(order.DueAt), "La entrega no puede ser anterior a la recepción.");
        if (initialPayment < 0 || initialPayment > order.Amount) ModelState.AddModelError("initialPayment", "El abono debe estar entre cero y el valor total.");
        if (!ModelState.IsValid) { TempData["Error"] = "No se pudo guardar. Revisa los datos y las fechas."; return RedirectToAction(nameof(Index)); }
        if (initialPayment > 0) order.Payments.Add(new Payment { Amount = initialPayment, PaidAt = DateTime.Now });
        db.WorkOrders.Add(order); await db.SaveChangesAsync();
        TempData["Message"] = "Orden registrada correctamente."; return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is not null) { db.WorkOrders.Remove(order); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
