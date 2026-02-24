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
    public class ProfesionalesController : ControllerBase
    {
        private readonly ClinicaContext _context;
        private readonly RepositorioProfesional _repoP;

        public ProfesionalesController(ClinicaContext context, RepositorioProfesional repoP)
        {
            _context = context;
            _repoP = repoP;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<IEnumerable<Profesional>>> GetProfesionales()
        {
            try
            {
                var lista = await _repoP.ObtenerProfesionales();
                if (lista == null || lista.Count == 0)
                {
                    return NotFound("No hay profesionales");
                }
                var listaLimpia = lista.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Apellido,
                    p.Matricula,
                    p.Telefono,
                    Especialidad = new { p.Especialidad.Id, p.Especialidad.Nombre },
                    Usuario = new
                    {
                        p.Usuario.Email,
                    },
                });
                return Ok(listaLimpia);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocurrio un error al obtener los profesionales.");
            }
        }

        [HttpGet("especialidad/{idEspecialidad}")] // GET: api/Profesionales/especialidad/1
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<IEnumerable<Profesional>>> GetProfesionalesPorEspecialidad(
            int idEspecialidad
        )
        {
            try
            {
                var lista = await _repoP.ObtenerPorEspecialidad(idEspecialidad);
                if (lista == null || lista.Count == 0)
                {
                    return NotFound("No hay profesionales con esa especialidad.");
                }
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocurrio un error al obtener los profesionales.");
            }
        }

        [HttpGet("{id}/dias-disponibles")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<IEnumerable<DateTime>>> GetDiasDisponibles(int id)
        {
            try
            {
                var profesionalExiste = await _repoP.ExisteProfesionalAsync(id);

                if (!profesionalExiste)
                {
                    return NotFound(new { mensaje = $"No se encontró el profesional con ID {id}" });
                }
                var fechas = await _repoP.ObtenerDiasDisponiblesPorProfesional(id);

                if (fechas == null)
                    return NotFound();

                return Ok(fechas);
            }
            catch (Exception ex)
            {
                return BadRequest("Ocurrio un error al obtener los dias disponibles.");
            }
        }

        [HttpGet("{id}/disponibilidad/{fecha}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<IEnumerable<ProfesionalHorario>>> GetHorariosDisponibles(
            int id,
            DateTime fecha
        )
        {
            try
            {
                var existe = await _repoP.ExisteProfesionalAsync(id);
                if (!existe)
                {
                    return NotFound(new { mensaje = "El profesional no existe." });
                }
                var horarios = await _repoP.ObtenerHorariosLibresAsync(id, fecha);

                return Ok(horarios);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
