using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    [Table("horarios")]
    public class Horario
    {
        [Key]
        public int Id { get; set; }
        public string Dia { get; set; }
        public TimeSpan Hora_inicio { get; set; }
        public TimeSpan Hora_fin { get; set; }
        public int duracion { get; set; }
    }
}
