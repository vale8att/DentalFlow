using DentalFlow.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class ReportsController(DentalFlowContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var orders = await db.WorkOrders.Include(x => x.Payments).ToListAsync();
        ViewBag.Contacts = await db.Contacts.CountAsync();
        ViewBag.Delivered = orders.Count(x => x.Status == "Entregado");
        ViewBag.Late = orders.Count(x => x.DueAt.Date < DateTime.Today && x.Status != "Entregado");
        ViewBag.Total = orders.Sum(x => x.Amount);
        ViewBag.Paid = orders.Sum(x => x.PaidTotal);
        ViewBag.Balance = orders.Sum(x => x.Balance);
        ViewBag.Statuses = new[] { "Recibido", "En proceso", "Terminado", "Entregado" }
            .Select(s => new { Status = s, Count = orders.Count(o => o.Status == s) }).ToList();
        return View(orders);
    }
}
