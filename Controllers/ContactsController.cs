using DentalFlow.Data;
using DentalFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Controllers;

public class ContactsController(DentalFlowContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Contacts.OrderBy(x => x.Name).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Contact contact)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Verifica los datos del formulario."; return RedirectToAction(nameof(Index)); }
        db.Contacts.Add(contact); await db.SaveChangesAsync();
        TempData["Message"] = "Registro guardado correctamente."; return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Contacts.FindAsync(id);
        if (item is not null) { db.Contacts.Remove(item); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
