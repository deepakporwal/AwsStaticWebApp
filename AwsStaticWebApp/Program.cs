using Serilog;
using MongoDB.Driver;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/apilog-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.UseSerilog();


builder.Services.AddControllers();
// MongoDB setup - replace the connection string or move it to configuration as needed.
// Note: the password contained an '@' and must be percent-encoded as '%40' in the URI.
var mongoConnectionString = "connection string";
builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(mongoConnectionString));
// Optionally register a specific database for injection. Replace "MyDatabase" with your DB name.
builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase("sample_mflix"));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapGet("/", () =>
{
    Log.Information("Home endpoint hit");
    return "API is running successfully!";
});

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
