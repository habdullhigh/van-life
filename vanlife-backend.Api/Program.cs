using Microsoft.EntityFrameworkCore;
using vanlife_backend.Api.Data;
using vanlife_backend.Api.Middleware;
using vanlife_backend.Api.Services;
using vanlife_backend.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();
builder.Services.AddScoped<IVansService, VansService>();
builder.Services.AddScoped<ISellerDashboardService, SellerDashboardService>();
builder.Services.AddScoped<IReviewsService, ReviewsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
