using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ClinicaApi.Repositorios;

namespace ClinicaApi.Controllers;

[ApiController]
[Route("api/[controller]")] // api/usuarios
public class UsuariosController : ControllerBase
{
    private readonly ClinicaContext _context;
    private readonly IConfiguration _configuration;
    private readonly RepositorioPaciente _repoP;
    private readonly RepositorioUsuario _repoU;

    public UsuariosController(
        ClinicaContext context,
        IConfiguration configuration,
        RepositorioPaciente repoP,
        RepositorioUsuario repoU
    )
    {
        _context = context;
        _configuration = configuration;
        _repoP = repoP;
        _repoU = repoU;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginRequest login)
    {
        try
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == login.Email);
            var hashedPassword = HashPassword(login.Password);
            if (usuario == null)
            {
                return Unauthorized("Credenciales incorrectas. Usuario no encontrado.");
            }
            if (hashedPassword != usuario.Password || login.Email != usuario.Email)
            {
                return Unauthorized("Credenciales incorrectas. Verifique sus credenciales.");
            }
            if (usuario.IdRol != 2)
            {
                return BadRequest(
                    new { mensaje = "Solo los pacientes pueden iniciar sesión en la App" }
                );
            }
            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p =>
                p.IdUsuario == usuario.Id
            );

            if (paciente == null)
            {
                return Unauthorized("Credenciales incorrectas. Paciente no encontrado.");
            }
            var token = GenerarToken(usuario, paciente.Id);

            return Ok(token);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    //Metodo para hashear la contraseña
    private string HashPassword(string password)
    {
        string hashed = Convert.ToBase64String(
            KeyDerivation.Pbkdf2(
                password: password,
                salt: System.Text.Encoding.ASCII.GetBytes(_configuration["Salt"]),
                prf: KeyDerivationPrf.HMACSHA1,
                iterationCount: 1000,
                numBytesRequested: 256 / 8
            )
        );
        return hashed;
    }

    //Metodo para generar token
    private string GenerarToken(Usuario usuario, int IdPaciente)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, usuario.Email ?? ""),
            new Claim("Rol", usuario.IdRol.ToString() ?? ""),
            new Claim("Id", usuario.Id.ToString()),
            new Claim("IdPaciente", IdPaciente.ToString()),
        };

        var secreto = _configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(secreto))
            throw new Exception("Error: La clave JWT no está configurada en appsettings.json");

        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secreto));
        var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24), // El token dura un día
            signingCredentials: credenciales
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // GET: api/usuarios/perfil
    [HttpGet("perfil")] // GET: api/usuarios/perfil
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult> GetPerfil()
    {
        try
        {
            var paciente = await ObtenerPaciente();
            if (paciente == null)
            {
                return NotFound("Paciente no encontrado.");
            }
            return Ok(
                new
                {
                    Id = paciente.Id,
                    Nombre = paciente.Nombre,
                    Apellido = paciente.Apellido,
                    Dni = paciente.Dni,
                    FechaNacimiento = paciente.FechaNacimiento.ToString("yyyy-MM-dd"),
                    Telefono = paciente.Telefono,
                    IdUsuario = paciente.IdUsuario,
                    Imagen = paciente.Imagen,
                    Usuario = new { Email = paciente.Usuario?.Email },
                }
            );
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    private async Task<Paciente?> ObtenerPaciente()
    {
        var usuarioIdClaim = User.FindFirst("Id")?.Value;

        if (string.IsNullOrEmpty(usuarioIdClaim))
        {
            return null;
        }
        int usuarioId = int.Parse(usuarioIdClaim);
        var paciente = _repoP.GetPacientePorUsuarioId(usuarioId);
        return await paciente;
    }

    [HttpPut("actualizar")] // PUT: api/usuarios/actualizar
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Actualizar([FromForm] string pacienteJson, IFormFile? imagen)
    {
        try
        {
            var pacienteActualizado = JsonConvert.DeserializeObject<Paciente>(pacienteJson);
            if (pacienteActualizado == null)
            {
                return BadRequest("Datos del paciente inválidos.");
            }

            var paciente = await ObtenerPaciente();
            if (paciente == null)
            {
                return NotFound("Paciente no encontrado.");
            }

            if (imagen != null && imagen.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes");
                Directory.CreateDirectory(uploads);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagen.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }

                paciente.Imagen = Path.Combine("imagenes", fileName).Replace("\\", "/");
            }

            paciente.Nombre = pacienteActualizado.Nombre;
            paciente.Apellido = pacienteActualizado.Apellido;
            paciente.Dni = pacienteActualizado.Dni;
            paciente.FechaNacimiento = pacienteActualizado.FechaNacimiento;
            paciente.Telefono = pacienteActualizado.Telefono;
            if (paciente.Usuario != null && pacienteActualizado.Usuario != null)
            {
                paciente.Usuario.Email = pacienteActualizado.Usuario.Email;
            }
            await _repoP.ActualizarPaciente(paciente);
            return Ok("Paciente actualizado correctamente.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpPost("email")] // POST: api/usuarios/email
    public async Task<IActionResult> OlvidoContrasena([FromForm] string email)
    {
        try
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("El email es requerido");
            }
            var usuario = await _repoU.ObtenerPorEmail(email);
            if (usuario == null)
            {
                return NotFound("El usuario no existe");
            }
            string nuevaPassword = GenerarPassword();
            string hashedPassword = HashPassword(nuevaPassword);
            bool actualizado = await _repoU.ActualizarClave(email, hashedPassword);
            if (actualizado)
            {
                await EnviarEmail(email, "Nueva clave", $"Tu clave es: {nuevaPassword}");
                return Ok("Revisa tu correo.");
            }

            return BadRequest("No se pudo actualizar la clave.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Ocurrio un error al reestablecer la contraseña");
        }
    }

    private string GenerarPassword()
    {
        string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(
            Enumerable.Repeat(caracteres, 8).Select(s => s[random.Next(s.Length)]).ToArray()
        );
    }

    private async Task EnviarEmail(string destinatario, string asunto, string cuerpo)
    {
        using (var mensaje = new MailMessage())
        {
            mensaje.To.Add(destinatario);
            mensaje.Subject = asunto;
            mensaje.Body = cuerpo;
            mensaje.IsBodyHtml = false;
            mensaje.From = new MailAddress("giulietta133@gmail.com", "Clinica");
            using (var smtp = new SmtpClient("smtp.gmail.com"))
            {
                smtp.Port = 587;
                smtp.Credentials = new NetworkCredential(
                    "giulietta133@gmail.com",
                    "anmb yyip ksrj hmlj"
                );
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(mensaje);
            }
        }
    }

    [HttpPut("cambiarClave")] // PUT: api/usuarios/cambiarClave
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> CambiarClave(
        [FromForm] string claveActual,
        [FromForm] string nuevaClave
    )
    {
        try
        {
            if (string.IsNullOrEmpty(claveActual) || string.IsNullOrEmpty(nuevaClave))
            {
                return BadRequest("Las claves son requeridas");
            }
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var usuario = await _repoU.ObtenerPorEmail(email);
            if (usuario == null)
            {
                return NotFound("El usuario no existe");
            }

            if (HashPassword(claveActual) != usuario.Password)
            {
                return BadRequest("La clave actual es incorrecta.");
            }
            string hashedPassword = HashPassword(nuevaClave);
            bool actualizado = await _repoU.ActualizarClave(email, hashedPassword);
            if (actualizado)
            {
                return Ok("Clave cambiada correctamente.");
            }
            return BadRequest("No se pudo cambiar la clave.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }
}
