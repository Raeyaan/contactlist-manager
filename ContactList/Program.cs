using Microsoft.EntityFrameworkCore;
using ContactList.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add EF Core DI
builder.Services.AddDbContext<ContactContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ContactContext")));

builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "contactRoute",
    pattern: "Contact/Detail/{id}/{slug}",
    defaults: new { controller = "Contact", action = "Detail" });

app.MapControllerRoute(
    name: "editRoute",
    pattern: "Contact/Edit/{id}/{slug}",
    defaults: new { controller = "Contact", action = "Edit" });

app.MapControllerRoute(
    name: "deleteRoute",
    pattern: "Contact/Delete/{id}/{slug}",
    defaults: new { controller = "Contact", action = "Delete" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
