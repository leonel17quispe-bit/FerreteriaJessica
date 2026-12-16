using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;
using pe.com.ferreteriajessica.Models.simples;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.SimplesController
{
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext db;

        public ClienteController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: ClienteController
        public ActionResult Index()
        {
            return View(db.Clientes.ToList());
        }

        // GET: ClienteController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: ClienteController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var cliente = db.Clientes.Find(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: ClienteController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var cliente = db.Clientes.Find(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: ClienteController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var cliente = db.Clientes.Find(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // GET: ClienteController/Enable
        [HttpGet]
        public ActionResult Enable()
        {
            var inactivos = db.Clientes
                .Where(c => c.estado == "Inactivo")
                .ToList();

            return View(inactivos);
        }

        // POST: ClienteController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("tipoDocumento", "numeroDocumento", "razonSocialNombres", "apellidos", "telefono", "correoElectronico", "direccionPrincipal", "estado")] Cliente obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Clientes.Add(obj);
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

        // POST: ClienteController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo", "tipoDocumento", "numeroDocumento", "razonSocialNombres", "apellidos", "telefono", "correoElectronico", "direccionPrincipal", "estado")] Cliente obj)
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

        // POST: ClienteController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cliente = db.Clientes.Find(id);
                if (cliente != null)
                {
                    cliente.estado = "Inactivo";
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

        // POST: ClienteController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable(int id)
        {
            try
            {
                var cliente = db.Clientes.Find(id);
                if (cliente != null)
                {
                    cliente.estado = "Activo";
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