using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    [Table("turnos")]
    public class Turno
    {
        [Key]
        public int Id { get; set; }

        [Column("id_paciente")]
        public int Id_paciente { get; set; }

        [Column("id_profesionalHorario")]
        public int Id_profesionalHorario { get; set; }

        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string Estado { get; set; }

        [ForeignKey("Id_paciente")]
        public virtual Paciente? Paciente { get; set; }

        [ForeignKey("Id_profesionalHorario")]
        public virtual ProfesionalHorario? ProfesionalHorario { get; set; }
    }
}
