using DonationAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add MVC services (required for Controller and Views)
builder.Services.AddControllersWithViews(); 

// Add Controllers (for your existing API endpoints and new MVC Controllers)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); 
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Production error handling
    app.UseExceptionHandler("/Home/Error"); 
    app.UseHsts();
}

// ❌ FIX: COMMENT OUT THIS LINE TO AVOID REDIRECT LOOP IN DEVELOPMENT 
// app.UseHttpsRedirection(); 

app.UseStaticFiles(); 

app.UseRouting();

app.UseAuthorization();

// NEW MVC Routing Configuration: Maps all requests to Controllers/Actions
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map existing pure API Controllers (if any remain)
app.MapControllers(); 

app.Run();