using TeamLongestPeriod.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ICsvWorkRecordParser, CsvWorkRecordParser>();
builder.Services.AddScoped<IEmployeePairService, EmployeePairService>();

var allowSpa = "AllowSpa";
builder.Services.AddCors(options =>
{
    options.AddPolicy(allowSpa, policy =>
        policy
            .WithOrigins("https://localhost:56647")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(allowSpa);
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
