using FinanzasApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Habilitar controladores
builder.Services.AddControllers();

// 2. Inyectar nuestro proveedor de conexiones Dapper
builder.Services.AddSingleton<DbConnectionProvider>();

// 3. Registrar MediatR para que gestione automáticamente los comandos y consultas CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// 4. Configurar CORS (Crucial para conectar con el Frontend HTML)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();