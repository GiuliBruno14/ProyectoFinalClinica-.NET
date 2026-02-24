using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaApi.Models
{
public class DisponibilidadDto
{
    public int Id_profesionalHorario { get; set; } 
    public string Dia { get; set; }
}
}