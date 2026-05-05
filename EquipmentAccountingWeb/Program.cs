using EquipmentAccountingWeb.Data;
using EquipmentAccountingWeb.Services;
using EquipmentAccountingWeb.Patterns;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton(InventoryContext.Instance);
builder.Services.AddScoped<InventoryService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => 
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

var app = builder.Build();

var db = InventoryContext.Instance;
if (!db.Equipments.Any()) {
    var item = EquipmentFactory.Create("pc", "Dell Optiplex", "INV-001");
    item.ClassroomNumber = "101";
    db.Equipments.Add(item);
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "list",
    pattern: "list",
    defaults: new { controller = "Equipment", action = "Index" });

app.MapControllerRoute(
    name: "home",
    pattern: "home",
    defaults: new { controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Lifetime.ApplicationStopping.Register(() => 
{
    Console.WriteLine("Зберігаємо дані перед виходом...");
    EquipmentAccountingWeb.Data.InventoryContext.Instance.SaveData();
});

app.Run();