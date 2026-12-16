using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class PagoController : Controller
    {
        private readonly ApplicationDbContext db;

        public PagoController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_pedido = null)
        {
            ViewBag.id_pedido = new SelectList(
                db.Pedidos.OrderBy(p => p.codigo).ToList(), "codigo", "codigo", id_pedido
            );
        }

        public ActionResult Index()
        {
            var pagos = db.Pagos
                .Include(p => p.pedido)
                .ToList();
            return View(pagos);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var pago = db.Pagos.Find(id);
            if (pago == null) return NotFound();

            CargarCombos(pago.id_pedido);
            return View(pago);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var pago = db.Pagos
                .Include(p => p.pedido)
                .FirstOrDefault(p => p.codigo == id);
            if (pago == null) return NotFound();

            return View(pago);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var pago = db.Pagos
                .Include(p => p.pedido)
                .FirstOrDefault(p => p.codigo == id);
            if (pago == null) return NotFound();

            return View(pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("fechaPago,montoPagado,estadoPago,codigoTransaccion,id_pedido")] Pago obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Pagos.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_pedido);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_pedido);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,fechaPago,montoPagado,estadoPago,codigoTransaccion,id_pedido")] Pago obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_pedido);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_pedido);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var pago = db.Pagos.Find(id);
                if (pago != null)
                {
                    db.Pagos.Remove(pago);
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