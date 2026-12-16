using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class MovimientoInventarioController : Controller
    {
        private readonly ApplicationDbContext db;

        public MovimientoInventarioController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_producto = null, int? id_usuario = null)
        {
            ViewBag.id_producto = new SelectList(
                db.Productos.OrderBy(p => p.nombre).ToList(), "codigo", "nombre", id_producto
            );
            ViewBag.id_usuario = new SelectList(
                db.Usuarios.OrderBy(u => u.nombreEmpleado).ToList(), "codigo", "nombreEmpleado", id_usuario
            );
        }

        public ActionResult Index()
        {
            var movimientos = db.MovimientosInventario
                .Include(m => m.producto)
                .Include(m => m.usuario)
                .ToList();
            return View(movimientos);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var movimiento = db.MovimientosInventario.Find(id);
            if (movimiento == null) return NotFound();

            CargarCombos(movimiento.id_producto, movimiento.id_usuario);
            return View(movimiento);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var movimiento = db.MovimientosInventario
                .Include(m => m.producto)
                .Include(m => m.usuario)
                .FirstOrDefault(m => m.codigo == id);
            if (movimiento == null) return NotFound();

            return View(movimiento);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var movimiento = db.MovimientosInventario
                .Include(m => m.producto)
                .Include(m => m.usuario)
                .FirstOrDefault(m => m.codigo == id);
            if (movimiento == null) return NotFound();

            return View(movimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("tipoMovimiento,cantidad,fechaMovimiento,justificacion,id_producto,id_usuario")] MovimientoInventario obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.MovimientosInventario.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_producto, obj.id_usuario);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_producto, obj.id_usuario);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,tipoMovimiento,cantidad,fechaMovimiento,justificacion,id_producto,id_usuario")] MovimientoInventario obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_producto, obj.id_usuario);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_producto, obj.id_usuario);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var movimiento = db.MovimientosInventario.Find(id);
                if (movimiento != null)
                {
                    db.MovimientosInventario.Remove(movimiento);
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