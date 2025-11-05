using Logisticstask.AppDbContext;
using Logisticstask.MiddleWare;
using Logisticstask.Repositories;
using Logisticstask.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<LogisticsDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddTransient<GlobalExceptionHandling>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IvendorRepo, VendorRepo>();
builder.Services.AddScoped<IContractPersonRepo, ContractPersonRepo>();
builder.Services.AddScoped<IcontractPersonService, contractPersonService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionHandling>();
app.UseAuthorization();

app.MapControllers();

app.Run();
