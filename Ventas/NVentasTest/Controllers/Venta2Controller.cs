using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class Venta2Controller : Controller
{
    private readonly AppDbContext _db;

    private readonly IHttpClientFactory _httpFactory;
    private const string BaseUrl = "http://localhost:5024/otro/";
    //private const string BaseUrl = "https://api.miservidor.com/producto/";//test

    public Venta2Controller(AppDbContext db, IHttpClientFactory httpFactory)
    {
        _db = db;
        _httpFactory = httpFactory;
    }

    //public Venta2Controller(AppDbContext db) => _db = db;//antes

    // GET: /Venta/Create
    public IActionResult Create() => View();

    // POST: /Venta/Create
    [HttpPost]
    public async Task<IActionResult> Create(Venta2CreateDto dto)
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
        var client = _httpFactory.CreateClient();
        var response = await client.GetAsync($"{BaseUrl}{id}");

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, "Error al llamar a la API");

        var json = await response.Content.ReadAsStringAsync();
        var venta0 = JsonSerializer.Deserialize<Venta2DetalleDto>(json,
                         new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var venta = new Venta
        {
            Id = id,
            Fecha = DateTime.Now,
            Detalles = new List<VentaDetalle>
            {
                new()
                {
                    Producto = venta0.Producto,
                    Precio   = venta0.Precio,
                    Cantidad = venta0.Cantidad
                }
            }
        };

        return View(venta);
    }

    /*// GET: /Venta/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var venta = await _db.Ventas
            .Include(v => v.Detalles)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null) return NotFound();
        return View(venta);
    }*/
}

// DTO simple para la vista de creación
public class Venta2CreateDto
{
    public string Producto { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}

// DTO simple para la vista de detalle
public class Venta2DetalleDto
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public string Producto { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}