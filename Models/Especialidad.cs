using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
    [Table("especialidades")]
    public class Especialidad
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}