using ClinicaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApi.Data
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options)
            : base(options) { }

        // Estas propiedades representan tablas
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Profesional> Profesionales { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<ProfesionalHorario> ProfesionalesHorarios { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<Historial> Historial { get; set; }
    }
}
