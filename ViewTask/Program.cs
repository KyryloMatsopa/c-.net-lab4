using ViewTask.Services;

var builder = WebApplication.CreateBuilder(args);

// ✅ MVC
builder.Services.AddControllersWithViews();

// ✅ DI для продуктів
builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build();

// ❗ Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Static files (css, js, images)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ✅ Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();
