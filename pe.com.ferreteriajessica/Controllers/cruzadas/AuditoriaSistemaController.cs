using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    [Authorize(Roles = "Administrador")]
    public class AuditoriaSistemaController : Controller
    {
        private readonly ApplicationDbContext db;

        public AuditoriaSistemaController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_usuario = null)
        {
            ViewBag.id_usuario = new SelectList(
                db.Usuarios.OrderBy(u => u.nombreEmpleado).ToList(), "codigo", "nombreEmpleado", id_usuario
            );
        }

        public ActionResult Index()
        {
            var auditorias = db.AuditoriasSistema
                .Include(a => a.usuario)
                .ToList();
            return View(auditorias);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View(new AuditoriaSistema { fechaRegistro = DateTime.Now });
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var auditoria = db.AuditoriasSistema.Find(id);
            if (auditoria == null) return NotFound();

            CargarCombos(auditoria.id_usuario);
            return View(auditoria);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var auditoria = db.AuditoriasSistema
                .Include(a => a.usuario)
                .FirstOrDefault(a => a.codigo == id);
            if (auditoria == null) return NotFound();

            return View(auditoria);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var auditoria = db.AuditoriasSistema
                .Include(a => a.usuario)
                .FirstOrDefault(a => a.codigo == id);
            if (auditoria == null) return NotFound();

            return View(auditoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("tablaModificada,operacion,descripcionCambio,fechaRegistro,id_usuario")] AuditoriaSistema obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.AuditoriasSistema.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_usuario);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_usuario);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,tablaModificada,operacion,descripcionCambio,fechaRegistro,id_usuario")] AuditoriaSistema obj)
        {
            if (id == null || id != obj.codigo) return BadRequest();

            var auditoria = db.AuditoriasSistema.Find(id);
            if (auditoria == null) return NotFound();

            if (!ModelState.IsValid)
            {
                CargarCombos(obj.id_usuario);
                return View(obj);
            }

            try
            {
                auditoria.tablaModificada = obj.tablaModificada;
                auditoria.operacion = obj.operacion;
                auditoria.descripcionCambio = obj.descripcionCambio;
                auditoria.fechaRegistro = obj.fechaRegistro;
                auditoria.id_usuario = obj.id_usuario;
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, "No se pudo actualizar el registro de auditoría.");
                CargarCombos(obj.id_usuario);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var auditoria = db.AuditoriasSistema.Find(id);
                if (auditoria != null)
                {
                    db.AuditoriasSistema.Remove(auditoria);
                    db.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                TempData["Error"] = "No se pudo eliminar el registro de auditoría.";
                return RedirectToAction(nameof(Index));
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
