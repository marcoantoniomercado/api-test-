using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProductosApi.Data;
using ProductosApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var details = new ValidationProblemDetails(context.ModelState)
            {
                Type =
                    "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.1",
                Title = "Uno o más datos de entrada no son válidos.",
                Status = StatusCodes.Status400BadRequest,
                Instance = context.HttpContext.Request.Path
            };
            var result = new BadRequestObjectResult(details);
            result.ContentTypes.Add("application/problem+json");
            return result;
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Productos API",
        Version = "v1",
        Description =
            "CRUD RESTful de productos con ASP.NET Core 8 y EF Core InMemory."
    });

    var xmlDocumentation = Path.Combine(
        AppContext.BaseDirectory,
        $"{typeof(Program).Assembly.GetName().Name}.xml");
    options.IncludeXmlComments(xmlDocumentation);
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductosDb"));
builder.Services.AddScoped<IProductoService, ProductoService>();

var app = builder.Build();

app.UseExceptionHandler();

// Requisito de la prueba: Swagger disponible en cualquier ambiente.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ProductosMvc}/{action=Index}/{id?}");

app.Run();

// Permite iniciar la aplicación completa desde las pruebas de integración.
public partial class Program;
