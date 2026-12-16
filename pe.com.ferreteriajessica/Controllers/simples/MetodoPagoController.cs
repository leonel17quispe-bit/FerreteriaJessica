using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;
using pe.com.ferreteriajessica.Models.simples;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.SimplesController
{
    public class MetodoPagoController : Controller
    {
        private readonly ApplicationDbContext db;

        public MetodoPagoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: MetodoPagoController
        public ActionResult Index()
        {
            return View(db.MetodosPago.ToList());
        }

        // GET: MetodoPagoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: MetodoPagoController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var metodoPago = db.MetodosPago.Find(id);
            if (metodoPago == null) return NotFound();

            return View(metodoPago);
        }

        // GET: MetodoPagoController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var metodoPago = db.MetodosPago.Find(id);
            if (metodoPago == null) return NotFound();

            return View(metodoPago);
        }

        // GET: MetodoPagoController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var metodoPago = db.MetodosPago.Find(id);
            if (metodoPago == null) return NotFound();

            return View(metodoPago);
        }

        // GET: MetodoPagoController/Enable
        [HttpGet]
        public ActionResult Enable()
        {
            var inactivos = db.MetodosPago
                .Where(m => m.estado == "Inactivo")
                .ToList();

            return View(inactivos);
        }

        // POST: MetodoPagoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("nombre", "estado")] MetodoPago obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.MetodosPago.Add(obj);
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

        // POST: MetodoPagoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo", "nombre", "estado")] MetodoPago obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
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

        // POST: MetodoPagoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var metodoPago = db.MetodosPago.Find(id);
                if (metodoPago != null)
                {
                    metodoPago.estado = "Inactivo";
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return RedirectToAction("Index");
            }
        }

        // POST: MetodoPagoController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable(int id)
        {
            try
            {
                var metodoPago = db.MetodosPago.Find(id);
                if (metodoPago != null)
                {
                    metodoPago.estado = "Activo";
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return RedirectToAction("Enable");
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