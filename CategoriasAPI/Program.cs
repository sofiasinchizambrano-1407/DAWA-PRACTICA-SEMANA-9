using CategoriasAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Una sola instancia conserva los datos entre solicitudes.
builder.Services.AddSingleton<CategoriaService>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
