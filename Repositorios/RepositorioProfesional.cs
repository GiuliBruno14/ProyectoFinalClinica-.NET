using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApi.Repositorios
{
    public class RepositorioProfesional
    {
        private readonly ClinicaContext _context;

        public RepositorioProfesional(ClinicaContext context)
        {
            _context = context;
        }

        public async Task<List<Profesional>> ObtenerProfesionales()
        {
            return await _context
                .Profesionales.Include(p => p.Especialidad)
                .Include(p => p.Usuario)
                .ToListAsync();
        }

        public async Task<List<Profesional>> ObtenerPorEspecialidad(int idEspecialidad)
        {
            return await _context
                .Profesionales.Include(p => p.Especialidad)
                .Where(p => p.Especialidad.Id == idEspecialidad)
                .ToListAsync();
        }

        public async Task<IEnumerable<DateTime>> ObtenerDiasDisponiblesPorProfesional(int id)
        {
            var hoy = DateTime.Today;
            var limite = hoy.AddMonths(1);
            var fechasDisponibles = new List<DateTime>();

            var diasAtencion = await _context
                .ProfesionalesHorarios.Include(ph => ph.Horario)
                .Where(ph => ph.IdProfesional == id)
                .Select(ph => ph.Horario.Dia)
                .Distinct()
                .ToListAsync();

            for (var date = hoy; date <= limite; date = date.AddDays(1))
            {
                string nombreDia = date.ToString(
                    "dddd",
                    new System.Globalization.CultureInfo("es-ES")
                );

                if (diasAtencion.Any(d => d.Equals(nombreDia, StringComparison.OrdinalIgnoreCase)))
                {
                    fechasDisponibles.Add(date);
                }
            }

            return fechasDisponibles;
        }

        public async Task<bool> ExisteProfesionalAsync(int idProfesional) =>
            await _context.Profesionales.AnyAsync(p => p.Id == idProfesional);

        public async Task<IEnumerable<ProfesionalHorario>> ObtenerHorariosLibresAsync(
            int idProfesional,
            DateTime fecha
        )
        {
            string nombreDia = fecha.ToString(
                "dddd",
                new System.Globalization.CultureInfo("es-ES")
            );

            var agendaDelDia = await _context
                .ProfesionalesHorarios.Include(ph => ph.Horario)
                .Where(ph =>
                    ph.IdProfesional == idProfesional
                    && ph.Horario.Dia.ToLower() == nombreDia.ToLower()
                )
                .ToListAsync();

            var idsOcupados = await _context
                .Turnos.Where(t => t.Fecha.Date == fecha.Date && t.Estado != "Cancelado")
                .Select(t => t.Id_profesionalHorario)
                .ToListAsync();

            return agendaDelDia.Where(a => !idsOcupados.Contains(a.Id)).ToList();
        }
    }
}
