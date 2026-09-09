using HeroForge.Application.Behaviors;
using HeroForge.Application.Characters;
using HeroForge.Application.Common;
using HeroForge.Data;
using HeroForge.Data.Queries;
using HeroForge.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<HeroForgeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("HeroForgeDb")));

builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
builder.Services.AddScoped<ICharacterQueries, CharacterQueries>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<HeroForgeDbContext>());

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateCharacterCommand).Assembly);
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(UnitOfWorkBehavior<,>));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
