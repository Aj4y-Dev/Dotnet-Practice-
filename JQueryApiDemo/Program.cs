
var builder = WebApplication.CreateBuilder(args);

// Register Web API controllers
builder.Services.AddControllers();

// Register API Explorer
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Enable default files
app.UseDefaultFiles();

// Enable static files
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

// Map API controllers
app.MapControllers();

app.Run();
