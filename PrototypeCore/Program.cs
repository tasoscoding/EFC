var builder = WebApplication.CreateBuilder(args);

// Inject services
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Configure server
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=LoginPage}/{action=Index}/{id?}");

app.Run();
