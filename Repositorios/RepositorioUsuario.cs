using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.EntityFrameworkCore;

public class RepositorioUsuario
{
    private readonly ClinicaContext _context;

    public RepositorioUsuario(ClinicaContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorEmail(string email)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> ActualizarClave(string email, string hashedPassword)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (usuario != null)
        {
            usuario.Password = hashedPassword;
            return await _context.SaveChangesAsync() > 0;
        }
        return false;
    }
}
