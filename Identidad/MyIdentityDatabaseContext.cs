using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi.Identidad
{
    public class MyIdentityDatabaseContext : IdentityDbContext<MyUser, MyRole, string>
    {
        public MyIdentityDatabaseContext(DbContextOptions<MyIdentityDatabaseContext> options)
            : base(options)
        {
        }
    }
}