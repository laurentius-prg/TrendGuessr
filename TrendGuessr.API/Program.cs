using Microsoft.OpenApi.Models;
using TrendGuessr.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("default") ?? 
    throw new InvalidOperationException("Missing database connectionString");
builder.Services.AddSingleton(new Database(connectionString));
var app = builder.Build();
await DatabaseInitializer.InitTablesAsync(app.Services.GetRequiredService<Database>());

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//app.MapGet();
app.Run();