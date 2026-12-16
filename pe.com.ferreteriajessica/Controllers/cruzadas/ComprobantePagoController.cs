using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class ComprobantePagoController : Controller
    {
        private readonly ApplicationDbContext db;

        public ComprobantePagoController(ApplicationDbContext context)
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
            var comprobantes = db.ComprobantesPago
                .Include(c => c.pedido)
                .ToList();
            return View(comprobantes);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var comprobante = db.ComprobantesPago.Find(id);
            if (comprobante == null) return NotFound();

            CargarCombos(comprobante.id_pedido);
            return View(comprobante);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var comprobante = db.ComprobantesPago
                .Include(c => c.pedido)
                .FirstOrDefault(c => c.codigo == id);
            if (comprobante == null) return NotFound();

            return View(comprobante);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var comprobante = db.ComprobantesPago
                .Include(c => c.pedido)
                .FirstOrDefault(c => c.codigo == id);
            if (comprobante == null) return NotFound();

            return View(comprobante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("tipoComprobante,numeroSerie,numeroCorrelativo,fechaEmision,igv,totalFacturado,id_pedido")] ComprobantePago obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.ComprobantesPago.Add(obj);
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
        public ActionResult Edit(int? id, [Bind("codigo,tipoComprobante,numeroSerie,numeroCorrelativo,fechaEmision,igv,totalFacturado,id_pedido")] ComprobantePago obj)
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
                var comprobante = db.ComprobantesPago.Find(id);
                if (comprobante != null)
                {
                    db.ComprobantesPago.Remove(comprobante);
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