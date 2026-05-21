namespace FinanzasApi.Domain;

public class Movimiento
{
    public int Id { get; set; }
    public int Usuario_Id { get; set; } 
    public decimal Monto { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}