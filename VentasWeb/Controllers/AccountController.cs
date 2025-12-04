using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Register
    [HttpGet]
    public IActionResult Register() => View();

    // POST: /Account/Register
    [HttpPost]
    public async Task<IActionResult> Register(string username, string password, string rol)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(rol))
        {
            ViewBag.Error = "Usuario, contraseña y rol son requeridos";
            return View();
        }

        // Verificar si ya existe
        if (await _context.Usuarios.AnyAsync(u => u.Nombre == username))
        {
            ViewBag.Error = "El usuario ya existe";
            return View();
        }

        var user = new Usuario
        {
            Nombre = username,
            Clave = _hasher.HashPassword(null!, password),
            Rol = rol
        };

        _context.Usuarios.Add(user);
        await _context.SaveChangesAsync();

        ViewBag.Message = "Usuario registrado correctamente. Ahora puedes iniciar sesión.";
        return RedirectToAction("Login");
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login() => View();

    // POST: /Account/Login
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = await _context.Usuarios.SingleOrDefaultAsync(u => u.Nombre == username);
        if (user != null)
        {
            var result = _hasher.VerifyHashedPassword(user, user.Clave, password);
            if (result == PasswordVerificationResult.Success)
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, user.Rol) };
                var identity = new ClaimsIdentity(claims, "Cookies");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("Cookies", principal);

                return RedirectToAction("Index", "Usuarios"); // redirige a lista de usuarios
            }
        }

        ViewBag.Error = "Usuario o contraseña inválidos";
        return View();
    }

    // GET: /Account/Logout
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Login");
    }

    // GET: /Account/AccessDenied
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
