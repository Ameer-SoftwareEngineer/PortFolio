using Microsoft.EntityFrameworkCore;
using PortFolio.Data.Db;
using PortFolio.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ CRITICAL FIX: FORCE MOCK DATA IN PRODUCTION
if (builder.Environment.IsDevelopment())
{
    // Development: Use database
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
    Console.WriteLine("🔧 Development mode: Using database");
}
else
{
    // Production: FORCE MOCK DATA (NO DATABASE)
    builder.Services.AddSingleton<IPortfolioRepository, MockDataService>();
    Console.WriteLine("🚀 Production mode: Using mock data (NO DATABASE)");
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Test endpoints
app.MapGet("/ping", () => "✅ Website is working! " + DateTime.Now);
app.MapGet("/health", () => Results.Json(new
{
    status = "healthy",
    timestamp = DateTime.Now,
    environment = app.Environment.EnvironmentName
,
}));

app.Run();