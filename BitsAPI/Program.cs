using BitsEFClasses.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
       .AddControllers()
         .AddJsonOptions(options =>
         {
              options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
         });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// load connection string from your JSON file
var json = File.ReadAllText("mySqlSettings.json");
using var doc = JsonDocument.Parse(json);
var root = doc.RootElement;
var connStr = root.GetProperty("connectionString").GetString();

// register db context
builder.Services.AddDbContext<BitsContext>(options =>
    options.UseMySql(connStr, ServerVersion.Parse("8.0.43-mysql")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapControllers();

app.Run();

