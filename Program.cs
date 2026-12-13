using DentalFlow.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddDbContext<DentalFlowContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DentalFlowDb")));

var app = builder.Build();
app.UseSession();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Crear usuario de prueba si no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DentalFlowContext>();
    context.Database.EnsureCreated(); // Asegura que la base de datos exista

    if (!context.Users.Any())
    {
        // Usuario: admin / Contraseña: 123456
        context.Users.Add(new DentalFlow.Models.User
        {
            Username = "admin",
            PasswordHash = Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes("123456")
                )
            ),
            Role = "Administrador"
        });
        context.SaveChanges();
    }
}
app.Run();
