using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
builder.Configuration.GetConnectionString("DefaultConnection")
));

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app=builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();

app.Run();