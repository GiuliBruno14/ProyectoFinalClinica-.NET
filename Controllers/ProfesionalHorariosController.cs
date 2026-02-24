using ClinicaApi.Data;
using ClinicaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ProfesionalHorariosController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public ProfesionalHorariosController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProfesionalHorario>>> GetProfesionalesHorarios()
        {
            return await _context
                .ProfesionalesHorarios.Include(ph => ph.Profesional)
                .Include(ph => ph.Horario)
                .ToListAsync();
        }
    }
}
