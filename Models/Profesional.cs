using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    [Table("profesionales")]
    public class Profesional
    {
        [Key]
        public int Id { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }

        [Column("id_especialidad")]
        public int Id_especialidad { get; set; }
        public string Matricula { get; set; }
        public string Telefono { get; set; }

        [Column("IdUsuario")]
        public int IdUsuario { get; set; }

        [ForeignKey("Id_especialidad")]
        public virtual Especialidad? Especialidad { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }
    }
}
