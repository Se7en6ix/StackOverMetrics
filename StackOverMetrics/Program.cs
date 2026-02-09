using StackOverMetrics.Application;
using StackOverMetrics.Extensions;
using StackOverMetrics.Infrastructure;
using StackOverMetrics.ModelBinders;

var builder = WebApplication.CreateBuilder(args);

// --- 1️ Configure Kestrel / listen URLs early ---
builder.WebHost.UseUrls("http://0.0.0.0:9090"); // Works in Docker and VS

// --- 2️ Register services ---
builder.Services
    .AddCorsPolicy()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi();
builder.Services.AddControllers(options =>
{
    // Insert at position 0 to run before default nullable int binder
    options.ModelBinderProviders.Insert(0, new TopNModelBinderProvider());
});

// --- 3️ Build the app ---
var app = builder.Build();

// --- 4️ Map endpoints & middleware ---
// OpenAPI must be mapped before Scalar UI
app.MapOpenApi();
app.UseScalarUi();

// Optional middleware for dev/testing
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// app.UseHttpsRedirection(); // Disabled for Docker simplicity

app.UseAuthorization();

app.MapControllers();

// --- 5️⃣ Run the app ---
app.Run();
