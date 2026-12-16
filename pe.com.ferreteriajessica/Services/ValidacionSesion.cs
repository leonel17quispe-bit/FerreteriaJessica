using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using pe.com.ferreteriajessica.Models.db;

namespace pe.com.ferreteriajessica.Services
{
    public class ValidacionSesion : CookieAuthenticationEvents
    {
        private readonly ApplicationDbContext db;

        public ValidacionSesion(ApplicationDbContext context)
        {
            db = context;
        }

        public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
        {
            var principal = context.Principal;
            var codigo = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var usuario = int.TryParse(codigo, out var id)
                ? await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.codigo == id)
                : null;

            if (usuario == null || usuario.estado != "Activo" ||
                usuario.rol != principal?.FindFirstValue(ClaimTypes.Role) ||
                usuario.loginUsername != principal?.FindFirstValue(ClaimTypes.Name) ||
                Huella(usuario.passwordHash) != principal?.FindFirstValue("VersionClave"))
            {
                context.RejectPrincipal();
                context.HttpContext.Session.Clear();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            context.HttpContext.Session.SetInt32("UsuarioCodigo", usuario.codigo);
            context.HttpContext.Session.SetString("UsuarioNombre", usuario.nombreEmpleado ?? "Usuario");
            context.HttpContext.Session.SetString("UsuarioRol", usuario.rol ?? "");
        }

        public static string Huella(string? hash)
        {
            return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(hash ?? "")));
        }
    }
}
