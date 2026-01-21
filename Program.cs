using Microsoft.EntityFrameworkCore;
using Projo.Models;
using Projo.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ProjoDbContext>(options =>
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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "counties",
    pattern: "Counties/{action=Index}/{id?}",
    defaults: new { controller = "Counties", action = "Index" });

app.MapControllerRoute(
    name: "wards",
    pattern: "Wards/{action=Index}/{id?}",
    defaults: new { controller = "Wards", action = "Index" });

app.MapControllerRoute(
    name: "sectors",
    pattern: "Sector/{action=Index}/{id?}",
    defaults: new { controller = "Sector", action = "Index" });

app.MapControllerRoute(
    name: "projects",
    pattern: "Project/{action=Index}/{id?}",
    defaults: new { controller = "Project", action = "Index" });

app.MapControllerRoute(
    name: "projectFeedbacks",
    pattern: "ProjectFeedback/{action=Index}/{id?}",
    defaults: new { controller = "ProjectFeedback", action = "Index" });

app.MapControllerRoute(
    name: "projectDocuments",
    pattern: "ProjectDocuments/{action=Index}/{id?}",
    defaults: new { controller = "ProjectDocuments", action = "Index" });

app.Run();
