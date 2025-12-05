using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class VentaController : Controller
{
    private readonly AppDbContext _db;

    public VentaController(AppDbContext db) => _db = db;

    // GET: /Venta/Create
    public IActionResult Create() => View();

    // POST: /Venta/Create
    [HttpPost]
    public async Task<IActionResult> Create(VentaCreateDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var venta = new Venta
        {
            Detalles = new List<VentaDetalle>
            {
                new()
                {
                    Producto = dto.Producto,
                    Precio   = dto.Precio,
                    Cantidad = dto.Cantidad
                }
            }
        };

        _db.Ventas.Add(venta);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = venta.Id });
    }

    // GET: /Venta/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var venta = await _db.Ventas
            .Include(v => v.Detalles)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null) return NotFound();
        return View(venta);
    }
}

// DTO simple para la vista de creación
public class VentaCreateDto
{
    public string Producto { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}