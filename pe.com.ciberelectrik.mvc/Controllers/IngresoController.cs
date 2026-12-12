using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class IngresoController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment env;
        private static readonly PasswordHasher<Usuario> hasher = new();

        public IngresoController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            db = context;
            env = environment;
        }

        // GET: Ingreso/Index
        [HttpGet]
        public IActionResult Index()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("usuario")))
            {
                return RedirectToAction("Index", "Menu");
            }
            return View();
        }

        // POST: Ingreso/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string txtUsu, string txtCla)
        {
            if (string.IsNullOrWhiteSpace(txtUsu) || string.IsNullOrWhiteSpace(txtCla))
            {
                ViewBag.Mensaje = "Por favor, ingrese su usuario y clave.";
                return View();
            }

            // Se busca solo por usuario; la clave se verifica contra el hash guardado
            var user = db.usuario.FirstOrDefault(u => u.usuario == txtUsu);

            if (user == null || !ClaveCorrecta(user, txtCla))
            {
                // Mismo mensaje para ambos casos, para no revelar qué usuarios existen
                ViewBag.Mensaje = "Usuario o clave incorrectos.";
                return View();
            }

            if (user.estado != "Activo")
            {
                ViewBag.Mensaje = "El usuario se encuentra deshabilitado.";
                return View();
            }

            // Guardar datos en sesión para mostrarlos en _Layout2.cshtml
            HttpContext.Session.SetString("codigo", user.codigo.ToString());
            HttpContext.Session.SetString("empleado", user.nombre ?? "");
            HttpContext.Session.SetString("usuario", user.usuario ?? "");
            HttpContext.Session.SetString("rol", string.IsNullOrWhiteSpace(user.rol) ? "Sin Rol" : user.rol);

            return RedirectToAction("Index", "Menu");
        }

        // GET: Ingreso/CerrarSesion
        [HttpGet]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Ingreso");
        }

        // SOLO DESARROLLO: genera el hash de una clave para insertar el primer usuario en SQL.
        // Ejemplo: https://localhost:xxxx/Ingreso/GenerarHash?clave=Admin123*
        // Bórralo cuando ya hayas creado tu usuario administrador.
        [HttpGet]
        public IActionResult GenerarHash(string clave)
        {
            if (!env.IsDevelopment()) return NotFound();
            if (string.IsNullOrWhiteSpace(clave)) return Content("Use ?clave=SuClave");
            return Content(hasher.HashPassword(new Usuario(), clave));
        }

        private static bool ClaveCorrecta(Usuario user, string clave)
        {
            if (string.IsNullOrEmpty(user.clave)) return false;
            try
            {
                var r = hasher.VerifyHashedPassword(user, user.clave, clave);
                return r != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                // El valor guardado no es un hash válido (por ejemplo, una clave en texto plano)
                return false;
            }
        }
    }
}