using Microsoft.EntityFrameworkCore;

namespace pe.com.ciberelectrik.mvc.Models.db
{
    // Aplicamos herencia hacia DbContext
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Por cada modelo generado debemos realizar un DbSet
        public DbSet<Categoria> categoria { get; set; }
        public DbSet<Cliente> cliente { get; set; }
        public DbSet<MetodoPago> metodopago { get; set; }
        public DbSet<Usuario> usuario { get; set; }
        public DbSet<Producto> producto { get; set; }
        public DbSet<Pedido> pedido { get; set; }
        public DbSet<DetallePedido> detallepedido { get; set; }
        public DbSet<Pago> pago { get; set; }
        public DbSet<ComprobantePago> comprobantepago { get; set; }
        public DbSet<MovimientoInventario> movimientoinventario { get; set; }
        public DbSet<AuditoriaSistema> auditoriasistema { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>().ToTable("categorias");
            modelBuilder.Entity<Cliente>().ToTable("clientes");
            modelBuilder.Entity<MetodoPago>().ToTable("metodo_pago");
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Producto>().ToTable("productos");
            modelBuilder.Entity<Pedido>().ToTable("pedidos");
            modelBuilder.Entity<DetallePedido>().ToTable("detalle_pedido");
            modelBuilder.Entity<Pago>().ToTable("pagos");
            modelBuilder.Entity<ComprobantePago>().ToTable("comprobante_pago");
            modelBuilder.Entity<MovimientoInventario>().ToTable("movimiento_inventario");
            modelBuilder.Entity<AuditoriaSistema>().ToTable("auditoria_sistema");
        }
    }
}