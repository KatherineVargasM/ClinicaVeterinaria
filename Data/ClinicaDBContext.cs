using ClinicaVeterinaria.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVeterinaria.Data
{
    public class ClinicaDBContext : DbContext
    {
        public ClinicaDBContext(DbContextOptions<ClinicaDBContext> options) : base(options)
        {
        }

        public DbSet<VeterinarioModel> Veterinarios { get; set; }
        public DbSet<PropietarioModel> Propietarios { get; set; }
        public DbSet<MascotaModel> Mascotas { get; set; }
        public DbSet<CitaMedicaModel> CitasMedicas { get; set; }
        public DbSet<TratamientoModel> Tratamientos { get; set; }
    }
}