using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    public class TurnoDto
    {
        public int Id_profesionalHorario { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        public string Fecha { get; set; }
        [Required(ErrorMessage = "La hora es requerida")]
        public string Hora { get; set; }

        public TurnoDto() { }

        public TurnoDto(int id_profesionalHorario, string fecha, string hora)
        {
            Id_profesionalHorario = id_profesionalHorario;
            Fecha = fecha;
            Hora = hora;
        }
    }
}
