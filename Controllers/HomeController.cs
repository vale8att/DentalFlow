using DentalFlow.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class HomeController(DentalFlowContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Orders = await db.WorkOrders.CountAsync();
        ViewBag.InProgress = await db.WorkOrders.CountAsync(x => x.Status == "En proceso");
        ViewBag.Pending = await db.WorkOrders.CountAsync(x => x.Status != "Entregado");
        ViewBag.Balance = await db.WorkOrders.Select(x => new { x.Amount, Paid = x.Payments.Sum(p => (decimal?)p.Amount) })
            .SumAsync(x => (decimal?)(x.Amount - (x.Paid ?? 0))) ?? 0;
        ViewBag.Recent = await db.WorkOrders.OrderByDescending(x => x.Id).Take(5).ToListAsync();
        return View();
    }

    public IActionResult Error() => View();
}
