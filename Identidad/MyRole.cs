using Microsoft.AspNetCore.Identity;

namespace IdentityApi.Identidad
{
    public class MyRole : IdentityRole
    {
        public string? Seccion { get; set; }
        public DateTime FechaAlta { get; set; }
    }
}