public class VentaDetalle
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public string Producto { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }

    public Venta? Venta { get; set; }
}