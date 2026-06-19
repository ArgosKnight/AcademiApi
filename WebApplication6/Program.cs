using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AcademiaDbContext>(options =>
    options.UseSqlServer(
        "Server=(localdb)\\MSSQLLocalDB;Database=Lab12;Trusted_Connection=True;TrustServerCertificate=True"));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();