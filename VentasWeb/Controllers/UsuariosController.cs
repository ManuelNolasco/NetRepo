using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

//[Authorize]
[Authorize(Roles = "admin")] //protejo todas las acciones de manejo de usuario
public class UsuariosController : Controller
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Usuarios/Index
    //[Authorize(Roles = "admin")] //acción
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await _context.Usuarios.ToListAsync();
            return View(users);
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Error inesperado: " + ex.Message;
            return View(new List<Usuario>());
        }
    }
}
