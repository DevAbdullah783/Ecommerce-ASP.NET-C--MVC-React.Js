using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using WebApplicationOne.Data;
using WebApplicationOne.Models;
using Vite.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDataProtection();
builder.Services.AddScoped<IPasswordHasher<CustomerModel>, PasswordHasher<CustomerModel>>();
builder.Services.AddViteServices(options =>
{
    options.Manifest = "manifest.json";
    options.Base = "dist";
    options.Server.PackageDirectory = "ClientApp";
    options.Server.AutoRun = true;
});


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}")
    .WithStaticAssets();



if (app.Environment.IsDevelopment())
{
    app.UseViteDevelopmentServer(true);
}
app.Run();