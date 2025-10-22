using Microsoft.EntityFrameworkCore; // Necesario para trabajar con DbContext y SQL Server
using TiendaWeb.Data; // Incluye tu TiendaContext y modelos

var builder = WebApplication.CreateBuilder(args);
// Crea el "builder" de la aplicación, que configura servicios, middlewares y otras opciones.


// ---------------------
// 1. Agregar servicios
// ---------------------

// Soporte para MVC: Controllers y Views
builder.Services.AddControllersWithViews();

// Soporte para API: controllers con [ApiController]
builder.Services.AddControllers(); // <<-- importante para los endpoints de API

// Configurar DbContext con SQL Server usando la cadena de conexión "DefaultConnection"
builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar Swagger para documentar la API
builder.Services.AddEndpointsApiExplorer(); // Explora los endpoints para Swagger
builder.Services.AddSwaggerGen(); // Genera la documentación Swagger


// ---------------------
// 2. Construir la aplicación
// ---------------------
var app = builder.Build();
// Construye la aplicación con la configuración y servicios definidos anteriormente


// ---------------------
// 3. Configurar middlewares
// ---------------------
if (app.Environment.IsDevelopment())
{
    // Solo en modo desarrollo se activa Swagger
    app.UseSwagger();       // Habilita la generación del JSON de Swagger
    app.UseSwaggerUI();     // Habilita la interfaz visual de Swagger en el navegador
}

app.UseHttpsRedirection(); // Redirige automáticamente HTTP a HTTPS
app.UseStaticFiles();      // Permite servir archivos estáticos como CSS, JS, imágenes

app.UseRouting();          // Habilita el sistema de rutas de ASP.NET Core
app.UseAuthorization();    // Middleware para autorización (permite proteger rutas)


// ---------------------
// 4. Configurar rutas
// ---------------------

// Mapea controllers de API (ProductosController, etc.)
app.MapControllers(); // <<-- clave para que Swagger detecte los endpoints API

// Mapea rutas MVC para páginas tradicionales
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// Si no se especifica controlador o acción, se usará HomeController y su acción Index
// {id?} significa que el parámetro "id" es opcional


// ---------------------
// 5. Ejecutar la aplicación
// ---------------------
app.Run(); // Inicia la aplicación y empieza a escuchar solicitudes
