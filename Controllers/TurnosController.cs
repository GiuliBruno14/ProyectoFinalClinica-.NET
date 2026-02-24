using ClinicaApi.Data;
using ClinicaApi.Models;
using ClinicaApi.Repositorios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnosController : ControllerBase
    {
        private readonly ClinicaContext _context;
        private readonly RepositorioTurno _repoT;

        public TurnosController(ClinicaContext context, RepositorioTurno repoT)
        {
            _context = context;
            _repoT = repoT;
        }

        [HttpGet("paciente")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<IEnumerable<object>>> GetTurnosPaciente()
        {
            try
            {
                var idPacienteClaim = User.FindFirst("IdPaciente")?.Value;

                if (string.IsNullOrEmpty(idPacienteClaim))
                {
                    return NotFound("Paciente no encontrado.");
                }

                await _repoT.ActualizarEstadosTurnos();
                int idPaciente = int.Parse(idPacienteClaim);

                var turnos = await _repoT.ObtenerTurnosPorPaciente(idPaciente);

                var data = turnos
                    .Select(t => new
                    {
                        Id = t.Id,
                        Fecha = t.Fecha.ToString("dd/MM/yyyy"),
                        Hora = t.Hora.ToString(@"hh\:mm"),
                        Estado = t.Estado,

                        Profesional = new
                        {
                            Id = t.ProfesionalHorario.Profesional.Id,
                            Nombre = t.ProfesionalHorario.Profesional.Nombre,
                            Apellido = t.ProfesionalHorario.Profesional.Apellido,
                            Especialidad = new
                            {
                                Nombre = t.ProfesionalHorario.Profesional.Especialidad.Nombre,
                            },
                        },
                    })
                    .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener turnos: " + ex.Message);
            }
        }

        [HttpPut("cancelar/{idTurno}")] // PUT: api/turnos/cancelar/{idTurno}
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> CancelarTurno(int idTurno)
        {
            try
            {
                var idPacienteClaim = User.FindFirst("IdPaciente")?.Value;
                if (string.IsNullOrEmpty(idPacienteClaim))
                {
                    return NotFound("Paciente no encontrado.");
                }
                int idPaciente = int.Parse(idPacienteClaim);
                var cancelado = await _repoT.CancelarTurno(idTurno, idPaciente);
                return Ok(cancelado);
            }
            catch
            {
                return StatusCode(500, "Error interno.");
            }
        }

        [HttpGet("diagnostico/{idTurno}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetDiagnostico(int idTurno)
        {
            try
            {
                var idPacienteClaim = User.FindFirst("IdPaciente")?.Value;
                if (string.IsNullOrEmpty(idPacienteClaim))
                {
                    return NotFound("Paciente no encontrado.");
                }

                int idPaciente = int.Parse(idPacienteClaim);
                var historial = await _repoT.ObtenerDetalleHistorialParaPaciente(idTurno, idPaciente);

                if (historial == null)
                {
                    return NotFound(
                        new { mensaje = "Aún no se ha cargado el diagnóstico para este turno." }
                    );
                }

                return Ok(new
                {
                    Id = historial.Id,
                    Id_turno = historial.Id_turno,
                    Diagnostico = historial.Diagnostico,
                    Tratamiento = historial.Tratamiento,
                    Observaciones = historial.Observaciones
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("confirmar")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Confirmar([FromBody] TurnoDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { error = "Datos del turno requeridos." });
                }

                var idPacienteClaim = User.FindFirst("IdPaciente")?.Value;
                if (string.IsNullOrEmpty(idPacienteClaim))
                {
                    return NotFound("Paciente no encontrado en el token.");
                }

                if (string.IsNullOrWhiteSpace(dto.Fecha) || string.IsNullOrWhiteSpace(dto.Hora))
                {
                    return BadRequest(new { error = "Fecha y hora son requeridas." });
                }

                if (!DateTime.TryParse(dto.Fecha, out DateTime fechaTurno))
                {
                    return BadRequest(new { error = "Formato de fecha inválido. Use yyyy-MM-dd." });
                }

                if (!TimeSpan.TryParse(dto.Hora, out TimeSpan horaTurno))
                {
                    return BadRequest(new { error = "Formato de hora inválido. Use HH:mm." });
                }

                int idPaciente = int.Parse(idPacienteClaim);

                var nuevoTurno = new Turno
                {
                    Id_paciente = idPaciente,
                    Id_profesionalHorario = dto.Id_profesionalHorario,
                    Fecha = fechaTurno,
                    Hora = horaTurno,
                    Estado = "Pendiente",
                };

                bool creado = await _repoT.CrearTurno(nuevoTurno);

                if (!creado)
                    return BadRequest("El horario seleccionado ya no está disponible.");

                return Ok(new { mensaje = "Turno solicitado con éxito. Estado: Pendiente" });
            }
            catch (Exception ex)
            {
                return BadRequest(
                    new { error = "Error al procesar los datos", detalle = ex.Message }
                );
            }
        }

        [HttpPut("reprogramar/{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Reprogramar(int id, [FromBody] TurnoDto dto)
        {
            try
            {
                var idPacienteClaim = User.FindFirst("IdPaciente")?.Value;
                if (string.IsNullOrEmpty(idPacienteClaim))
                {
                    return NotFound("Paciente no encontrado en el token.");
                }

                if (dto == null)
                {
                    return BadRequest(new { error = "Datos del turno requeridos." });
                }

                if (string.IsNullOrWhiteSpace(dto.Fecha) || string.IsNullOrWhiteSpace(dto.Hora))
                {
                    return BadRequest(new { error = "Fecha y hora son requeridas." });
                }

                if (!DateTime.TryParse(dto.Fecha, out _) || !TimeSpan.TryParse(dto.Hora, out _))
                {
                    return BadRequest(new { error = "Formato de fecha (yyyy-MM-dd) u hora (HH:mm) inválido." });
                }

                int idPaciente = int.Parse(idPacienteClaim);
                var reprogramado = await _repoT.ReprogramarTurno(id, idPaciente, dto);

                if (reprogramado)
                {
                    return Ok(new { mensaje = "Turno reprogramado con éxito" });
                }

                return BadRequest(
                    "No se pudo realizar la reprogramación. Verifique los datos."
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
