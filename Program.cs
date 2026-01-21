global using Microsoft.EntityFrameworkCore;
global using wards.Models;
global using wards.Data;
global using System.Diagnostics;
global using Microsoft.AspNetCore.Mvc;
//global using wards.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DevelopmentManagementSystemContext>(options =>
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
    name: "wards",
    pattern: "Wards/{action=Index}/{id?}",
    defaults: new { controller = "Wards" });

app.MapControllerRoute(
    name: "projects",
    pattern: "Projects/{action=Index}/{id?}",
    defaults: new { controller = "Projects" });

app.MapControllerRoute(
    name: "projectfeedbacks",
    pattern: "ProjectFeedbacks/{action=Index}/{id?}",
    defaults: new { controller = "ProjectFeedbacks" });

app.MapControllerRoute(
    name: "projectdocuments",
    pattern: "ProjectDocuments/{action=Index}/{id?}",
    defaults: new { controller = "ProjectDocuments" });


app.Run();
