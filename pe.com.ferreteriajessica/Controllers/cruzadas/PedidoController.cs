using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.db;
using System.Diagnostics;

namespace pe.com.ferreteriajessica.Controllers.CruzadasController
{
    public class PedidoController : Controller
    {
        private readonly ApplicationDbContext db;

        public PedidoController(ApplicationDbContext context)
        {
            db = context;
        }

        private void CargarCombos(int? id_cliente = null, int? id_usuario = null, int? id_metodo_pago = null)
        {
            ViewBag.id_cliente = new SelectList(
                db.Clientes.Where(c => c.estado == "Activo").OrderBy(c => c.razonSocialNombres).ToList(),
                "codigo",
                "razonSocialNombres",
                id_cliente
            );
            ViewBag.id_usuario = new SelectList(
                db.Usuarios.OrderBy(u => u.nombreEmpleado).ToList(),
                "codigo",
                "nombreEmpleado",
                id_usuario
            );
            ViewBag.id_metodo_pago = new SelectList(
                db.MetodosPago.Where(m => m.estado == "Activo").OrderBy(m => m.nombre).ToList(),
                "codigo",
                "nombre",
                id_metodo_pago
            );
        }

        public ActionResult Index()
        {
            var pedidos = db.Pedidos
                .Include(p => p.cliente)
                .Include(p => p.usuario)
                .Include(p => p.metodopago)
                .OrderBy(p => p.codigo)
                .ToList();
            return View(pedidos);
        }

        public ActionResult Create()
        {
            CargarCombos();
            var modelo = new Pedido
            {
                fechaPedido = DateTime.Now,
                estadoPedido = "Pendiente",
                estado = "Activo"
            };
            return View(modelo);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var pedido = db.Pedidos.Find(id);
            if (pedido == null) return NotFound();

            CargarCombos(pedido.id_cliente, pedido.id_usuario, pedido.id_metodo_pago);
            return View(pedido);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return BadRequest();

            var pedido = db.Pedidos
                .Include(p => p.cliente)
                .Include(p => p.usuario)
                .Include(p => p.metodopago)
                .FirstOrDefault(p => p.codigo == id);
            if (pedido == null) return NotFound();

            return View(pedido);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var pedido = db.Pedidos
                .Include(p => p.cliente)
                .Include(p => p.usuario)
                .Include(p => p.metodopago)
                .FirstOrDefault(p => p.codigo == id);
            if (pedido == null) return NotFound();

            return View(pedido);
        }

        public ActionResult Enable(int? id)
        {
            if (id == null) return BadRequest();

            var pedido = db.Pedidos
                .Include(p => p.cliente)
                .Include(p => p.usuario)
                .Include(p => p.metodopago)
                .FirstOrDefault(p => p.codigo == id);
            if (pedido == null) return NotFound();

            return View(pedido);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("fechaPedido,modalidadEntrega,direccionEntrega,montoTotal,estadoPedido,estado,id_cliente,id_usuario,id_metodo_pago")] Pedido obj)
        {
            try
            {
                if (obj.fechaPedido == default)
                {
                    obj.fechaPedido = DateTime.Now;
                }

                if (string.IsNullOrWhiteSpace(obj.estadoPedido))
                {
                    obj.estadoPedido = "Pendiente";
                }

                if (string.IsNullOrWhiteSpace(obj.estado))
                {
                    obj.estado = "Activo";
                }

                // Si no viene id_usuario del formulario, asignar usuario de sesión o el primero disponible
                if (obj.id_usuario <= 0)
                {
                    var sessionUserId = HttpContext.Session.GetInt32("id_usuario");
                    if (sessionUserId.HasValue && sessionUserId.Value > 0)
                    {
                        obj.id_usuario = sessionUserId.Value;
                    }
                    else
                    {
                        var primerUsuario = db.Usuarios.OrderBy(u => u.codigo).FirstOrDefault();
                        if (primerUsuario != null)
                        {
                            obj.id_usuario = primerUsuario.codigo;
                            ModelState.Remove(nameof(obj.id_usuario));
                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    db.Pedidos.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }

                CargarCombos(obj.id_cliente, obj.id_usuario, obj.id_metodo_pago);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError("", "No se pudo guardar el pedido: " + (ex.InnerException?.Message ?? ex.Message));
                CargarCombos(obj.id_cliente, obj.id_usuario, obj.id_metodo_pago);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, [Bind("codigo,fechaPedido,modalidadEntrega,direccionEntrega,montoTotal,estadoPedido,estado,id_cliente,id_usuario,id_metodo_pago")] Pedido obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.id_cliente, obj.id_usuario, obj.id_metodo_pago);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ModelState.AddModelError("", "Error al actualizar el pedido: " + (ex.InnerException?.Message ?? ex.Message));
                CargarCombos(obj.id_cliente, obj.id_usuario, obj.id_metodo_pago);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var pedido = db.Pedidos.Find(id);
                if (pedido != null)
                {
                    pedido.estado = "Inactivo";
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
                var pedido = db.Pedidos.Find(id);
                if (pedido != null)
                {
                    pedido.estado = "Activo";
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