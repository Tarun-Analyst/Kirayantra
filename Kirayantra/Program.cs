using Kirayantra.Models;
using Kirayantra.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.Configure<RentSettings>(
    builder.Configuration.GetSection("Rent"));
builder.Services.AddSingleton<DataStore>();
builder.Services.AddSingleton<PhotoStore>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Rooms}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();