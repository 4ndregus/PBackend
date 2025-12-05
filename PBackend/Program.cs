using Microsoft.EntityFrameworkCore;
using PBackend.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// registra los controladores
builder.Services.AddControllers();

// se registra el contexto de la base de datos con PostgreSQL y la cadena de conexión desde appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// aplicar migraciones al inicio
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
	try
	{
		var dbContext = services.GetRequiredService<AppDbContext>();

		// aplica las migraciones pendientes y crea la base de datos y las tablas si no existen
		dbContext.Database.Migrate();
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Error al aplicar migraciones a la base de datos: {ex.Message}");
        throw;
	}
}



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// se fuerza el uso de https
app.UseHttpsRedirection();

// autorización
app.UseAuthorization();

// mapear los controladores a los endpoints HTTP
app.MapControllers();

app.Run();

/// <summary>
/// Clase parcial Program para las pruebas de integración.
/// </summary>
public partial class Program
{
}