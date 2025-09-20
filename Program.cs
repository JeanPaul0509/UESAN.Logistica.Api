using Microsoft.EntityFrameworkCore;
using UESAN.Logistica.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _confing = builder.Configuration;
var cnx = _confing.GetConnectionString("DevConnection");
builder.Services.AddDbContext<LogisticaContext>
    (options => options.UseSqlServer(cnx));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
