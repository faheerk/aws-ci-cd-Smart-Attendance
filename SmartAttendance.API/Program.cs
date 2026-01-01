using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configure MongoDB
try
{
    var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDb");
    var mongoClient = new MongoClient(mongoConnectionString);
    var databaseName = builder.Configuration["DatabaseName"];

    // Register the database service so other parts of the app can use it
    builder.Services.AddSingleton<IMongoDatabase>(sp => mongoClient.GetDatabase(databaseName));
    Console.WriteLine("✅ MongoDB Configuration Loaded");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ MongoDB Setup Error: {ex.Message}");
}
builder.Services.AddSingleton<SmartAttendance.API.Services.MongoDbService>();

// Allow ANY frontend to talk to us (For development only)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll"); // <--- Turn it on!

// 3. Configure Pipeline
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();