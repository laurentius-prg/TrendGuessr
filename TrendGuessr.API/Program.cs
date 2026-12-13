using Microsoft.Data.Sqlite;
using Microsoft.OpenApi.Models;
using System.Data;
using TrendGuessr.API;
using TrendGuessr.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("default") ?? 
    throw new InvalidOperationException("Missing database connectionString");
builder.Services.AddScoped<IDbConnection>(_ => new SqliteConnection(connectionString));
builder.Services.AddScoped<IGuessService, GuessService>();
builder.Services.AddScoped<ITrendService, TrendService>();
var app = builder.Build();
using (var connection = new SqliteConnection(connectionString))
{
    var initializer = new DatabaseInitializer(connection);
    await initializer.InitTablesAsync();
}
app.MapTrendEndpoints();
app.MapGuessEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.Run();