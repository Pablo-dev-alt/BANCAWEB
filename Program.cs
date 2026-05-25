using BancaWeb.Data;
using BancaWeb.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("BancaDB"));
builder.Services.AddScoped<CuentaService>();
builder.Services.AddScoped<MovimientoService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapControllerRoute("default", "{controller=Cuenta}/{action=Index}/{id?}");
app.Run();