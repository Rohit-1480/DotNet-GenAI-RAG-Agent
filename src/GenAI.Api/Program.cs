using GenAI.Application.Interfaces;
using GenAI.Infrastructure.AI;
using GenAI.Infrastructure.Context;
using GenAI.Infrastructure.Prompting;
using GenAI.Infrastructure.Text;
using Microsoft.Extensions.DependencyInjection;
using GenAI.Infrastructure.Similarity;
using GenAI.Infrastructure.Storage;
using GenAI.Infrastructure.Documents;
using GenAI.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;
using GenAI.Infrastructure.Persistence;
using GenAI.Infrastructure.Services;
//using GenAI.Application.Interfaces;
//using GenAI.Infrastructure.Documents;
var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddScoped<IChatService, MockChatService>();
builder.Services.AddScoped<IChatService>(sp =>
{
    //var configuration = sp.GetRequiredService<IConfiguration>();

    //var apiKey = configuration["OpenAI:ApiKey"]
    //    ?? throw new InvalidOperationException("OpenAI API key is not configured.");
    //var promptOptions = configuration
    //    .GetSection("OpenAI:SystemPrompt")
    //    .Get<PromptOptions>()
    //    ?? throw new InvalidOperationException("OpenAI prompt configuration is not configured.");
    ////var systemPrompt = configuration["OpenAI:SystemPrompt"]
    ////?? throw new InvalidOperationException("OpenAI system prompt is not configured.");

    //return new OpenAIChatService(apiKey, promptOptions);
    var configuration = sp.GetRequiredService<IConfiguration>();

    //var apiKey = configuration["OpenAI:ApiKey"]
    //    ?? throw new InvalidOperationException("OpenAI API key is not configured.");
    var apiKey = configuration["OpenAI:ApiKey"];

    if (string.IsNullOrWhiteSpace(apiKey))
        throw new InvalidOperationException(
            "OpenAI API key is not configured.");
    var promptBuilder = sp.GetRequiredService<IPromptBuilder>();

    return new OpenAIChatService(apiKey, promptBuilder);
});
builder.Services.AddScoped<IPromptBuilder>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();

    var promptOptions = configuration
        .GetSection("OpenAI:SystemPrompt")
        .Get<PromptOptions>()
        ?? throw new InvalidOperationException(
            "OpenAI prompt configuration is not configured.");

    return new PromptBuilder(promptOptions);
});
builder.Services.AddScoped<IAzureOpenAIChatService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();

    var endpoint = configuration["AzureOpenAI:Endpoint"]
        ?? throw new InvalidOperationException(
            "Azure OpenAI endpoint is not configured.");

    var deploymentName = configuration["AzureOpenAI:DeploymentName"]
        ?? throw new InvalidOperationException(
            "Azure OpenAI deployment name is not configured.");

    var promptBuilder = sp.GetRequiredService<IPromptBuilder>();

    return new AzureOpenAIChatService(
        endpoint,
        deploymentName,
        promptBuilder);
});




builder.Services.AddScoped<IForexPromptBuilder, ForexPromptBuilder>();
builder.Services.AddScoped<IForexChatService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();

    var apiKey = configuration["OpenAI:ApiKey"];

    if (string.IsNullOrWhiteSpace(apiKey))
        throw new InvalidOperationException(
            "OpenAI API key is not configured.");

    return new OpenAIForexChatService(apiKey);
});

builder.Services.AddScoped<IContextProvider, SimpleContextProvider>();
builder.Services.AddScoped<ICustomerSupportService, CustomerSupportService>();
builder.Services.AddScoped<ITextChunker, SimpleTextChunker>();
builder.Services.AddScoped<IEmbeddingService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var apiKey = configuration["OpenAI:ApiKey"]
        ?? throw new InvalidOperationException("OpenAI API key is not configured.");
    return new OpenAIEmbeddingService(apiKey);
});
builder.Services.AddScoped<ISimilarityService, CosineSimilarityService>();
builder.Services.AddScoped<ITransactionStatusService,TransactionStatusService>();
//builder.Services.AddSingleton<IDocumentChunkStore, InMemoryDocumentChunkStore>();

var dbPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "GenAI.db");

builder.Services.AddDbContext<GenAIDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));
//builder.Services.AddDbContext<GenAIDbContext>(options =>
//    options.UseSqlite($"Data Source={dbPath}")
//           .EnableSensitiveDataLogging()
//           .LogTo(Console.WriteLine, LogLevel.Information));
//builder.Services.AddDbContext<GenAIDbContext>(options =>
//    options.UseSqlite(
//        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDocumentChunkStore, SqliteDocumentChunkStore>();
builder.Services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
builder.Services.AddScoped<PdfTextExtractor>();
builder.Services.AddScoped<IPdfDocumentIngestionService,PdfDocumentIngestionService>();
builder.Services.AddScoped<DocxTextExtractor>();
builder.Services.AddScoped<IDocxDocumentIngestionService,DocxDocumentIngestionService>();
builder.Services.AddScoped<IDocumentManagementService, DocumentManagementService>();
builder.Services.AddScoped<ISemanticSearchService, SemanticSearchService>();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
	 app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
