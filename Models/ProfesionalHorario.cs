using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    [Table("profesional_horario")]
    public class ProfesionalHorario
    {
        [Key]
        public int Id { get; set; }
        public int IdProfesional { get; set; }
        public int IdHorario { get; set; }

        [ForeignKey("idProfesional")]
        public virtual Profesional? Profesional { get; set; }

        [ForeignKey("idHorario")]
        public virtual Horario? Horario { get; set; }
    }
}
