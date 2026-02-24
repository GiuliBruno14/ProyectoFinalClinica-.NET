using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApi.Repositorios
{
    public class RepositorioTurno
    {
        private readonly ClinicaContext _context;

        public RepositorioTurno(ClinicaContext context)
        {
            _context = context;
        }

        public async Task<List<Turno>> ObtenerTurnosPorPaciente(int idPaciente)
        {
            return await _context
                .Turnos.Include(t => t.ProfesionalHorario)
                .ThenInclude(ph => ph.Profesional)
                .ThenInclude(p => p.Especialidad)
                .Where(t => t.Id_paciente == idPaciente)
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.Hora)
                .ToListAsync();
        }

        public async Task<bool> CancelarTurno(int idTurno, int idPaciente)
        {
            var turno = await _context.Turnos.FirstOrDefaultAsync(t =>
                t.Id == idTurno && t.Id_paciente == idPaciente
            );

            if (turno == null)
                return false;

            turno.Estado = "Cancelado";
            _context.Turnos.Update(turno);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Historial> ObtenerDetalleHistorial(int idTurno)
        {
            return await _context.Historial.FirstOrDefaultAsync(h => h.Id_turno == idTurno);
        }

        public async Task<Historial?> ObtenerDetalleHistorialParaPaciente(int idTurno, int idPaciente)
        {
            var turno = await _context.Turnos
                .FirstOrDefaultAsync(t => t.Id == idTurno && t.Id_paciente == idPaciente);
            if (turno == null)
                return null;

            return await _context.Historial.FirstOrDefaultAsync(h => h.Id_turno == idTurno);
        }

        public async Task ActualizarEstadosTurnos()
        {
            var ahora = DateTime.Now;

            var turnosVencidos = await _context
                .Turnos.Where(t =>
                    (t.Fecha.Date < ahora.Date)
                    || (t.Fecha.Date == ahora.Date && t.Hora <= ahora.TimeOfDay))
                .Where(t => t.Estado == "Confirmado" || t.Estado == "Pendiente")
                .ToListAsync();

            if (turnosVencidos.Any())
            {
                foreach (var turno in turnosVencidos)
                {
                    if (turno.Estado == "Confirmado")
                    {
                        turno.Estado = "Realizado";
                    }
                    else if (turno.Estado == "Pendiente")
                    {
                        turno.Estado = "Cancelado";
                    }
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CrearTurno(Turno turno)
        {
            var existe = await _context.Turnos.AnyAsync(t =>
                t.Id_profesionalHorario == turno.Id_profesionalHorario
                && t.Fecha == turno.Fecha
                && t.Estado != "Cancelado"
            );

            if (existe)
                return false;

            _context.Turnos.Add(turno);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ReprogramarTurno(int idTurno, int idPaciente, TurnoDto dto)
        {
            var turno = await _context.Turnos.FirstOrDefaultAsync(t =>
                t.Id == idTurno && t.Id_paciente == idPaciente
            );

            if (turno == null)
                return false;

            if (!DateTime.TryParse(dto.Fecha, out DateTime nuevaFecha))
                return false;

            var slotOcupado = await _context.Turnos.AnyAsync(t =>
                t.Id_profesionalHorario == dto.Id_profesionalHorario
                && t.Fecha.Date == nuevaFecha.Date
                && t.Estado != "Cancelado"
                && t.Id != idTurno
            );

            if (slotOcupado)
                return false;

            turno.Fecha = nuevaFecha;
            turno.Hora = TimeSpan.Parse(dto.Hora);
            turno.Id_profesionalHorario = dto.Id_profesionalHorario;
            turno.Estado = "Pendiente";

            _context.Turnos.Update(turno);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
