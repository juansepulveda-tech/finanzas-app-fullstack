using Dapper;
using FinanzasApi.Infrastructure;
using MediatR;

namespace FinanzasApi.Application.Commands;

// CQRS: Definición del comando para insertar datos
public record CreateMovimientoCommand(int UsuarioId, decimal Monto, string Tipo, string Categoria) : IRequest<bool>;

public class CreateMovimientoHandler : IRequestHandler<CreateMovimientoCommand, bool>
{
    private readonly DbConnectionProvider _dbProvider;

    public CreateMovimientoHandler(DbConnectionProvider dbProvider)
    {
        _dbProvider = dbProvider;
    }

    public async Task<bool> Handle(CreateMovimientoCommand request, CancellationToken cancellationToken)
    {
        using var connection = _dbProvider.CreateConnection();
        const string sql = @"INSERT INTO movimientos (usuario_id, monto, tipo, categoria, fecha) 
                             VALUES (@UsuarioId, @Monto, @Tipo, @Categoria, @Fecha)";
        
        var rows = await connection.ExecuteAsync(sql, new 
        { 
            request.UsuarioId, 
            request.Monto, 
            request.Tipo, 
            request.Categoria, 
            Fecha = DateTime.Now.ToString("yyyy-MM-dd") 
        });

        return rows > 0;
    }
}