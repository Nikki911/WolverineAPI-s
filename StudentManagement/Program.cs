using Marten;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Connection string 'Postgres' not found.");
// 2. Configure Marten (Persistence)
builder.Services.AddMarten(opts =>
{
    opts.Connection(connectionString);
    opts.DatabaseSchemaName = "students";
})
.IntegrateWithWolverine(); // Ties Marten transactions to Wolverine messages

// 3. Configure Wolverine (Messaging/Endpoints)
builder.Host.UseWolverine(opts =>
{
    opts.Policies.AutoApplyTransactions(); // Automatically saves Marten changes on success
});

// ADD THIS LINE HERE:
builder.Services.AddWolverineHttp();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();   
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}// 4. Map the Slices
app.MapWolverineEndpoints();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
    options.RoutePrefix = string.Empty; // Swagger at root (/)
});
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
