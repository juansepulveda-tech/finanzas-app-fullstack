using Dapper;
using FinanzasApi.Domain;
using FinanzasApi.Infrastructure;
using MediatR;

namespace FinanzasApi.Application.Queries;

// CQRS: Definición de la Query de lectura
public record GetMovimientosQuery(int UsuarioId) : IRequest<IEnumerable<Movimiento>>;

// Manejador que ejecuta la consulta con Dapper
public class GetMovimientosHandler : IRequestHandler<GetMovimientosQuery, IEnumerable<Movimiento>>
{
    private readonly DbConnectionProvider _dbProvider;

    public GetMovimientosHandler(DbConnectionProvider dbProvider)
    {
        _dbProvider = dbProvider;
    }

    public async Task<IEnumerable<Movimiento>> Handle(GetMovimientosQuery request, CancellationToken cancellationToken)
    {
        using var connection = _dbProvider.CreateConnection();
        const string sql = "SELECT * FROM movimientos WHERE usuario_id = @UsuarioId ORDER BY fecha DESC";
        
        return await connection.QueryAsync<Movimiento>(sql, new { UsuarioId = request.UsuarioId });
    }
}