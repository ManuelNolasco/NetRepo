using System.Data;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VentasWeb.Models;

namespace VentasWeb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Privacy2()
    {
        // Agrego columnas de prueba
        DataTable salesData = new DataTable();
        salesData.Columns.Add("Id", typeof(int));
        salesData.Columns.Add("Product", typeof(string));
        salesData.Columns.Add("Quantity", typeof(int));
        salesData.Columns.Add("TotalPrice", typeof(decimal));

        // Agrego datos de prueba
        salesData.Rows.Add(1, "Laptop", 2, 1500.00m);
        salesData.Rows.Add(2, "Smartphone", 5, 2000.00m);
        salesData.Rows.Add(3, "Tablet", 3, 900.00m);

        // Crear el archivo CSV
        var lines = new List<string>();
        var header = string.Join(",", salesData.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
        lines.Add(header);

        lines.AddRange(salesData.AsEnumerable().Select(row => 
            string.Join(",", row.ItemArray.Select(field => field.ToString()))));

        // Preparar el contenido del archivo CSV
        var csvContent = string.Join("\n", lines);
        var byteContent = System.Text.Encoding.UTF8.GetBytes(csvContent);
        var stream = new MemoryStream(byteContent);

        // Retornar el archivo CSV como un archivo descargable
        return File(stream, "text/csv", "ventas.csv");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
