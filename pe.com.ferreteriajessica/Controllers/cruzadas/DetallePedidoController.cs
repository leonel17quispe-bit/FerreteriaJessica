using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class DetallePedidoController : Controller
    {
        private readonly ApplicationDbContext db;

        public DetallePedidoController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_pedido = null, int? id_producto = null)
        {
            ViewBag.id_pedido = new SelectList(
                db.Pedidos.OrderBy(p => p.codigo).ToList(), "codigo", "codigo", id_pedido
            );
            ViewBag.id_producto = new SelectList(
                db.Productos.OrderBy(p => p.nombre).ToList(), "codigo", "nombre", id_producto
            );
        }

        public ActionResult Index()
        {
            var detalles = db.DetallesPedido
                .Include(d => d.pedido)
                .Include(d => d.producto)
                .ToList();
            return View(detalles);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var detalle = db.DetallesPedido.Find(id);
            if (detalle == null) return NotFound();

            CargarCombos(detalle.id_pedido, detalle.id_producto);
            return View(detalle);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var detalle = db.DetallesPedido
                .Include(d => d.pedido)
                .Include(d => d.producto)
                .FirstOrDefault(d => d.codigo == id);
            if (detalle == null) return NotFound();

            return View(detalle);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var detalle = db.DetallesPedido
                .Include(d => d.pedido)
                .Include(d => d.producto)
                .FirstOrDefault(d => d.codigo == id);
            if (detalle == null) return NotFound();

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("cantidad,precioUnitarioHistorico,subtotal,id_pedido,id_producto")] DetallePedido obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.DetallesPedido.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_pedido, obj.id_producto);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_pedido, obj.id_producto);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,cantidad,precioUnitarioHistorico,subtotal,id_pedido,id_producto")] DetallePedido obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_pedido, obj.id_producto);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_pedido, obj.id_producto);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var detalle = db.DetallesPedido.Find(id);
                if (detalle != null)
                {
                    db.DetallesPedido.Remove(detalle);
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