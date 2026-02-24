using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApi.Repositorios
{
    public class RepositorioPaciente
    {
        private readonly ClinicaContext _context;

        public RepositorioPaciente(ClinicaContext context)
        {
            _context = context;
        }

        public async Task<Paciente?> GetPacientePorUsuarioId(int usuarioId)
        {
            return await _context
                .Pacientes.Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.IdUsuario == usuarioId);
        }

        public async Task<int> ActualizarPaciente(Paciente paciente)
        {
            _context.Pacientes.Update(paciente);
            return await _context.SaveChangesAsync();
        }
    }
}
