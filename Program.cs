using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SmartTicketAnalyzer.Data;
using SmartTicketAnalyzer.Services;
using SmartTicketAnalyzer.Validation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register the LLM analyzer service
builder.Services.AddHttpClient<ILLMAnalyzerService, GroqLlamaAnalyzerService>();

// Register FluentValidation validators
builder.Services.AddValidatorsFromAssemblyContaining<TicketRequestDtoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
