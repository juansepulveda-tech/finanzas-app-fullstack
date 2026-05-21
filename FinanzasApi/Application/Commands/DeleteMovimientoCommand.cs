using Dapper;
using FinanzasApi.Infrastructure;
using MediatR;

namespace FinanzasApi.Application.Commands;

// CQRS: Definición del comando para eliminar datos
public record DeleteMovimientoCommand(int Id, int UsuarioId) : IRequest<bool>;

public class DeleteMovimientoHandler : IRequestHandler<DeleteMovimientoCommand, bool>
{
    private readonly DbConnectionProvider _dbProvider;

    public DeleteMovimientoHandler(DbConnectionProvider dbProvider)
    {
        _dbProvider = dbProvider;
    }

    public async Task<bool> Handle(DeleteMovimientoCommand request, CancellationToken cancellationToken)
    {
        using var connection = _dbProvider.CreateConnection();
        const string sql = "DELETE FROM movimientos WHERE id = @Id AND usuario_id = @UsuarioId";
        
        var rows = await connection.ExecuteAsync(sql, new { request.Id, request.UsuarioId });
        return rows > 0;
    }
}