using Azure.AI.OpenAI;
using Azure.Search.Documents;
using Azure;
using SmartAIChatBot.Data;
using SmartAIChatBot.Repositories;
using SmartAIChatBot.Services;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SmartAIChatBot.Interfaces;
using Serilog;
using SmartAIChatBot.Caching;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddApplicationInsightsTelemetry();
builder.Services.AddSingleton(_ =>
    new SearchClient(new Uri(builder.Configuration["AzureSearch:Endpoint"]),
    builder.Configuration["AzureSearch:IndexName"],
    new AzureKeyCredential(builder.Configuration["AzureSearch:ApiKey"])));

builder.Services.AddSingleton(_ =>
    new AzureOpenAIClient(new Uri(builder.Configuration["AzureOpenAI:Endpoint"]),
    new AzureKeyCredential(builder.Configuration["AzureOpenAI:ApiKey"])));

builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IStructuredKnowledgeRepository, StructuredKnowledgeRepository>();
builder.Services.AddScoped<IUnstructuredKnowledgeRepository, UnstructuredKnowledgeRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ICacheService, MemoryCacheService>();
builder.Services.AddHttpClient<ISearchIndexerService, SearchIndexerService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();
try
{
    Log.Information("Starting up chat bot application");
    app.Run();
}
    catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
