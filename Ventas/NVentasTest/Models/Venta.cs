public class Venta
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public List<VentaDetalle> Detalles { get; set; } = new();
}