using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;
using pe.com.ferreteriajessica.Models.simples;
using pe.com.ferreteriajessica.Services;

namespace pe.com.ferreteriajessica.Controllers
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class IngresoController : Controller
    {
        private readonly ApplicationDbContext db;
        // private readonly IPasswordHasher<Usuario> hasher;

        public IngresoController(ApplicationDbContext context/*, IPasswordHasher<Usuario> passwordHasher¨*/ )
        {
            db = context;
          //  hasher = passwordHasher;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Menu");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("Ingreso")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string? txtUsu, string? txtCla)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Menu");

            ViewBag.Usuario = txtUsu;
            if (string.IsNullOrWhiteSpace(txtUsu) || string.IsNullOrEmpty(txtCla) ||
                txtUsu.Length > 50 || txtCla.Length > 128)
            {
                ViewBag.Mensaje = "Ingrese un usuario y una contraseña válidos.";
                return View();
            }

            /* var usuario = await db.Usuarios.FirstOrDefaultAsync(u =>
                 u.loginUsername == txtUsu.Trim() && u.estado == "Activo");
             var resultado = PasswordVerificationResult.Failed;
             if (usuario != null && !string.IsNullOrEmpty(usuario.passwordHash))
             {
                 try
                 {
                     resultado = hasher.VerifyHashedPassword(usuario, usuario.passwordHash, txtCla);
                 }
                 catch (FormatException)
                 {
                     resultado = PasswordVerificationResult.Failed;
                 }
             }*/
            var usuario = await db.Usuarios.FirstOrDefaultAsync(u =>
     u.loginUsername == txtUsu.Trim() && u.estado == "Activo");

            bool claveValida = usuario != null &&
                !string.IsNullOrEmpty(usuario.passwordHash) &&
                usuario.passwordHash == txtCla;

            if (usuario == null || !claveValida ||
                (usuario.rol != "Administrador" && usuario.rol != "Vendedor" && usuario.rol != "Almacenero"))
            {
                ViewBag.Mensaje = "Usuario o contraseña incorrectos.";
                return View();
            }

            /*
            if (usuario == null || 
                (usuario.rol != "Administrador" && usuario.rol != "Vendedor" && usuario.rol != "Almacenero"))
            {
                ViewBag.Mensaje = "Usuario o contraseña incorrectos.";
                return View();
            }
            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.passwordHash = hasher.HashPassword(usuario, txtCla);
                await db.SaveChangesAsync();
            }*/

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.codigo.ToString()),
                new Claim(ClaimTypes.Name, usuario.loginUsername!),
                new Claim(ClaimTypes.Role, usuario.rol!),
                new Claim("NombreEmpleado", usuario.nombreEmpleado ?? usuario.loginUsername!),
                new Claim("VersionClave", ValidacionSesion.Huella(usuario.passwordHash))
            };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UsuarioCodigo", usuario.codigo);
            HttpContext.Session.SetString("UsuarioNombre", usuario.nombreEmpleado ?? usuario.loginUsername!);
            HttpContext.Session.SetString("UsuarioRol", usuario.rol!);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad), new AuthenticationProperties { IsPersistent = false });

            return RedirectToAction("Index", "Menu");
        }

        [HttpGet]
        public IActionResult MenuPrincipal()
        {
            return RedirectToAction("Index", "Menu");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            return View();
        }

        [HttpPost]
        [ActionName("Logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarLogout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            Response.StatusCode = 403;
            return View();
        }
    }
}