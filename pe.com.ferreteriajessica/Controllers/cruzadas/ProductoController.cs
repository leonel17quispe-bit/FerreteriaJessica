using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext db;

        public ProductoController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_categoria = null)
        {
            ViewBag.id_categoria = new SelectList(
                db.Categorias.OrderBy(c => c.nombre).ToList(), "codigo", "nombre", id_categoria
            );
        }

        public ActionResult Index()
        {
            var productos = db.Productos
                .Include(p => p.categoria)
                .ToList();
            return View(productos);
        }

        public ActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var producto = db.Productos.Find(id);
            if (producto == null) return NotFound();

            CargarCombos(producto.id_categoria);
            return View(producto);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var producto = db.Productos
                .Include(p => p.categoria)
                .FirstOrDefault(p => p.codigo == id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var producto = db.Productos
                .Include(p => p.categoria)
                .FirstOrDefault(p => p.codigo == id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        // GET: ProductoController/Enable
        [HttpGet]
        public ActionResult Enable()
        {
            var inactivos = db.Productos
                .Include(p => p.categoria)
                .Where(p => p.estado == "Inactivo")
                .ToList();

            return View(inactivos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("nombre,descripcionTecnica,precioVenta,stockActual,stockMinimo,estado,id_categoria")] Producto obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Productos.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_categoria);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_categoria);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,nombre,descripcionTecnica,precioVenta,stockActual,stockMinimo,estado,id_categoria")] Producto obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_categoria);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.id_categoria);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var producto = db.Productos.Find(id);
                if (producto != null)
                {
                    producto.estado = "Inactivo";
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Enable(int id)
        {
            try
            {
                var producto = db.Productos.Find(id);
                if (producto != null)
                {
                    producto.estado = "Activo";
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