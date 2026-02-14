using CamaraStream.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Agregar SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Servir archivos estáticos (wwwroot)
app.UseDefaultFiles();
app.UseStaticFiles();

// Mapear el hub de SignalR
app.MapHub<StreamHub>("/streamhub");

app.Run();
