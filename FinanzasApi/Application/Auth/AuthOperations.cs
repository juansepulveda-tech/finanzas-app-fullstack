using Dapper;
using FinanzasApi.Infrastructure;
using MediatR;

namespace FinanzasApi.Application.Auth;

// --- LOGIN ---
public record LoginQuery(string Correo, string Contrasena) : IRequest<int?>;
public class LoginHandler : IRequestHandler<LoginQuery, int?>
{
    private readonly DbConnectionProvider _db;
    public LoginHandler(DbConnectionProvider db) => _db = db;
    public async Task<int?> Handle(LoginQuery request, CancellationToken ct)
    {
        using var conn = _db.CreateConnection();
        // Usamos la clase Usuario para evitar la advertencia de 'dynamic'
        var user = await conn.QueryFirstOrDefaultAsync<FinanzasApi.Domain.Usuario>(
            "SELECT id, contrasena FROM usuarios WHERE correo = @Correo", new { request.Correo });
            
        // Validamos usando user.Contrasena (con C mayúscula)
        if (user != null && BCrypt.Net.BCrypt.Verify(request.Contrasena, user.Contrasena)) 
            return user.Id;
            
        return null;
    }
}

// --- REGISTRO ---
public record RegisterCommand(string Nombre, string Correo, string Contrasena) : IRequest<bool>;
public class RegisterHandler : IRequestHandler<RegisterCommand, bool>
{
    private readonly DbConnectionProvider _db;
    public RegisterHandler(DbConnectionProvider db) => _db = db;
    public async Task<bool> Handle(RegisterCommand request, CancellationToken ct)
    {
        using var conn = _db.CreateConnection();
        var hash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena);
        var sql = "INSERT INTO usuarios (nombre, correo, contrasena) VALUES (@Nombre, @Correo, @Hash)";
        return await conn.ExecuteAsync(sql, new { request.Nombre, request.Correo, Hash = hash }) > 0;
    }
}

// --- RECUPERAR CONTRASEÑA ---
public record UpdatePasswordCommand(string Correo, string NuevaContrasena) : IRequest<bool>;
public class UpdatePasswordHandler : IRequestHandler<UpdatePasswordCommand, bool>
{
    private readonly DbConnectionProvider _db;
    public UpdatePasswordHandler(DbConnectionProvider db) => _db = db;
    public async Task<bool> Handle(UpdatePasswordCommand request, CancellationToken ct)
    {
        using var conn = _db.CreateConnection();
        var hash = BCrypt.Net.BCrypt.HashPassword(request.NuevaContrasena);
        return await conn.ExecuteAsync("UPDATE usuarios SET contrasena = @Hash WHERE correo = @Correo", new { Hash = hash, request.Correo }) > 0;
    }
}