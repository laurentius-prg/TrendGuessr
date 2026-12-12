using Microsoft.Data.Sqlite;
using Microsoft.OpenApi.Models;
using System.Data;
using TrendGuessr.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("default") ?? 
    throw new InvalidOperationException("Missing database connectionString");
builder.Services.AddScoped<IDbConnection>(_ => new SqliteConnection(connectionString));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitTablesAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//app.MapGet();
app.MapControllers();
app.Run();