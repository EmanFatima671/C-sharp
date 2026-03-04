using form.Models;
using Microsoft.EntityFrameworkCore;
using form.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("formDbContextConnection") ?? throw new InvalidOperationException("Connection string 'formDbContextConnection' not found.");

// Add services to the container.
builder.Services.AddControllersWithViews();
var confiqration = builder.Configuration;
builder.Services.AddDbContext<StudentDbContext>(option => 
  option.UseSqlServer(confiqration.GetConnectionString("dbcc"))

);

builder.Services.AddDefaultIdentity<formUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<formDbContext>();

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

app.Run();
