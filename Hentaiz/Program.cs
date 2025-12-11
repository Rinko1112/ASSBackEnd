using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var conn = builder.Configuration.GetConnectionString("GameDB") ?? "Server=(localdb)\\mssqllocaldb;Database=GameDB;Trusted_Connection=True;TrustServerCertificate=True";
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlServer(conn)
);

var app = builder.Build();

// Ensure database created and seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();