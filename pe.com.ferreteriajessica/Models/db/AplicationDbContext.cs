using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using pe.com.ferreteriajessica.Models.Cruzadas;
using pe.com.ferreteriajessica.Models.simples;

namespace pe.com.ferreteriajessica.Models.db
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor? httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor? httpContextAccessor = null) : base(options)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            AgregarRegistrosDeAuditoria();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            AgregarRegistrosDeAuditoria();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void AgregarRegistrosDeAuditoria()
        {
            ChangeTracker.DetectChanges();
            var cambios = ChangeTracker.Entries()
                .Where(entry => entry.Entity is not AuditoriaSistema &&
                    entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .ToList();

            var usuarioClaim = httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? usuarioId = int.TryParse(usuarioClaim, out var id) ? id : null;

            foreach (var entry in cambios)
            {
                var operacion = entry.State switch
                {
                    EntityState.Added => "INSERT",
                    EntityState.Modified => "UPDATE",
                    EntityState.Deleted => "DELETE",
                    _ => "CAMBIO"
                };
                var tabla = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name;
                var propiedades = entry.Properties
                    .Where(property => property.Metadata.Name != "passwordHash" &&
                        (entry.State != EntityState.Modified || property.IsModified))
                    .Select(property =>
                    {
                        var anterior = entry.State == EntityState.Added ? null : property.OriginalValue;
                        var nuevo = entry.State == EntityState.Deleted ? null : property.CurrentValue;
                        return entry.State switch
                        {
                            EntityState.Added => $"{property.Metadata.Name}={FormatoAuditoria(nuevo)}",
                            EntityState.Deleted => $"{property.Metadata.Name}={FormatoAuditoria(anterior)}",
                            _ => $"{property.Metadata.Name}: {FormatoAuditoria(anterior)} -> {FormatoAuditoria(nuevo)}"
                        };
                    });

                var descripcion = string.Join("; ", propiedades);
                if (descripcion.Length == 0)
                    descripcion = "Se modificaron datos protegidos.";

                AuditoriasSistema.Add(new AuditoriaSistema
                {
                    tablaModificada = tabla.Length > 50 ? tabla[..50] : tabla,
                    operacion = operacion,
                    descripcionCambio = descripcion,
                    fechaRegistro = DateTime.UtcNow,
                    id_usuario = usuarioId
                });
            }
        }

        private static string FormatoAuditoria(object? valor)
        {
            var texto = valor?.ToString() ?? "(nulo)";
            return texto.Length > 300 ? texto[..300] + "…" : texto;
        }

        // Tablas Simples
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        // Tablas Cruzadas
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<ComprobantePago> ComprobantesPago { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<AuditoriaSistema> AuditoriasSistema { get; set; }
    }
}
