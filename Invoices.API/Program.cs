using Invoices.API.Middlewares;
using Invoices.Application.InterfaceServices;
using Invoices.Application.Services;
using Invoices.Core;
using Invoices.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<InvoicesDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IInvoiceServices, InvoiceServices>();
builder.Services.AddScoped<IInvoiceLineItemServices, InvoiceLineItemServices>();




var app = builder.Build();

app.UseDefaultFiles();  // هيدور على index.html تلقائياً
app.UseStaticFiles();   // هيخدم الـ wwwroot

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
