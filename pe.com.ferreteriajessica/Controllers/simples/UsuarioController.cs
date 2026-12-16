using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;
using pe.com.ferreteriajessica.Models.simples;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.SimplesController
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IPasswordHasher<Usuario> hasher;

        public UsuarioController(ApplicationDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            db = context;
            hasher = passwordHasher;
        }

        // GET: UsuarioController
        public ActionResult Index()
        {
            return View(db.Usuarios.ToList());
        }

        // GET: UsuarioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: UsuarioController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var usuario = db.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            usuario.passwordHash = null;
            return View(usuario);
        }

        // GET: UsuarioController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var usuario = db.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // GET: UsuarioController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var usuario = db.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // GET: UsuarioController/Enable
        [HttpGet]
        public ActionResult Enable()
        {
            var inactivos = db.Usuarios
                .Where(u => u.estado == "Inactivo")
                .OrderBy(u => u.nombreEmpleado)
                .ToList();
            return View(inactivos);
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("nombreEmpleado", "loginUsername", "passwordHash", "rol", "estado")] Usuario obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (obj.passwordHash!.Length < 12 || obj.passwordHash.Length > 128)
                    {
                        ModelState.AddModelError("passwordHash", "Ingrese entre 12 y 128 caracteres.");
                        return View(obj);
                    }
                    obj.passwordHash = hasher.HashPassword(obj, obj.passwordHash);
                    db.Usuarios.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View(obj);
            }
        }

        // POST: UsuarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo", "nombreEmpleado", "loginUsername", "passwordHash", "rol", "estado")] Usuario obj)
        {
            if (id != obj.codigo) return BadRequest();
            var usuario = db.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            if (string.IsNullOrEmpty(obj.passwordHash))
                ModelState.Remove("passwordHash");
            else if (obj.passwordHash.Length < 12 || obj.passwordHash.Length > 128)
                ModelState.AddModelError("passwordHash", "Ingrese entre 12 y 128 caracteres.");

            if (!ModelState.IsValid) return View(obj);

            try
            {
                usuario.nombreEmpleado = obj.nombreEmpleado;
                usuario.loginUsername = obj.loginUsername;
                usuario.rol = obj.rol;
                usuario.estado = obj.estado;
                if (!string.IsNullOrEmpty(obj.passwordHash))
                    usuario.passwordHash = hasher.HashPassword(usuario, obj.passwordHash);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError("", "No se pudo actualizar el usuario.");
                return View(obj);
            }
        }

        // POST: UsuarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var usuario = db.Usuarios.Find(id);
                if (usuario != null)
                {
                    usuario.estado = "Inactivo";
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View();
            }
        }

        // POST: UsuarioController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable(int id)
        {
            var usuario = db.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            try
            {
                usuario.estado = "Activo";
                db.SaveChanges();
                return RedirectToAction(nameof(Enable));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudo habilitar el usuario.";
                return RedirectToAction(nameof(Enable));
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
