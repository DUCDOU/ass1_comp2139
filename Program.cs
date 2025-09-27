using Microsoft.EntityFrameworkCore;
using assignment_1_comp2139_main.Models;
using assignment_1_comp2139_main.Data;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddControllersWithViews();


builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        if (db.Database.CanConnect())
        {
            Console.WriteLine("✅ PostgreSQL connected successfully!");
        }
        else
        {
            Console.WriteLine("❌ Cannot connect to PostgreSQL!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ DB connection error: " + ex.Message);
    }
}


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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();