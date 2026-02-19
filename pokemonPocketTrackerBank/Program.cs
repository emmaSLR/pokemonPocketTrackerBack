using Microsoft.EntityFrameworkCore;
using pokemonPocketTrackerBank.Properties;
using pokemonPocketTrackerBank.Services;
using pokemonPocketTrackerBank.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<SerieValidator>();
builder.Services.AddScoped<ExtensionValidator>();
builder.Services.AddScoped<ISerieService, SerieService>();
builder.Services.AddScoped<IExtensionService, ExtensionService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=pk_app.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
