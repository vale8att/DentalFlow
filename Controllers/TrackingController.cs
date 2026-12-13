using DentalFlow.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class TrackingController(DentalFlowContext db) : Controller
{
    private static readonly string[] Allowed = ["Recibido", "En proceso", "Terminado", "Entregado"];
    public async Task<IActionResult> Index() => View(await db.WorkOrders.OrderByDescending(x => x.Id).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null || !Allowed.Contains(status)) return BadRequest("Orden o estado no válido.");
        order.Status = status; await db.SaveChangesAsync();
        TempData["Message"] = "Estado actualizado."; return RedirectToAction(nameof(Index));
    }
}
