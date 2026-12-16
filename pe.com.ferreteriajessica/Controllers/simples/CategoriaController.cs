using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;
using pe.com.ferreteriajessica.Models.simples;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.SimplesController
{
    public class CategoriaController : Controller
    {
        private readonly ApplicationDbContext db;

        public CategoriaController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: CategoriaController
        public ActionResult Index()
        {
            return View(db.Categorias.ToList());
        }

        // GET: CategoriaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // GET: CategoriaController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var categoria = db.Categorias.Find(id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // GET: CategoriaController/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var categoria = db.Categorias.Find(id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // GET: CategoriaController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var categoria = db.Categorias.Find(id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // GET: CategoriaController/Enable
        [HttpGet]
        public ActionResult Enable()
        {
            var inactivos = db.Categorias
                .Where(c => c.estado == "Inactivo")
                .ToList();

            return View(inactivos);
        }

        // POST: CategoriaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("nombre", "descripcion", "estado")] Categoria obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Categorias.Add(obj);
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

        // POST: CategoriaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo", "nombre", "descripcion", "estado")] Categoria obj)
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

        // POST: CategoriaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var categoria = db.Categorias.Find(id);
                if (categoria != null)
                {
                    categoria.estado = "Inactivo";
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

        // POST: CategoriaController/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable(int id)
        {
            try
            {
                var categoria = db.Categorias.Find(id);
                if (categoria != null)
                {
                    categoria.estado = "Activo";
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