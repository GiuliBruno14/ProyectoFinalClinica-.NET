using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    public class Historial
    {
        public int Id { get; set; }
        public int Id_turno { get; set; } // FK hacia la tabla Turnos
        public string Tratamiento { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }

        [ForeignKey("Id_turno")]
        public Turno Turno { get; set; }
    }
}
