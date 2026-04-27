using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Simulacro_Parcial_1.Models;

namespace Simulacro_Parcial_1.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

public DbSet<Simulacro_Parcial_1.Models.Mascotas> Mascotas { get; set; } = default!;
}
