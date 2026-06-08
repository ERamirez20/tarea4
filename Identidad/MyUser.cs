using Microsoft.AspNetCore.Identity;

namespace IdentityApi.Identidad
{
    public class MyUser : IdentityUser
    {
        public string? NumeroLegajo { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}