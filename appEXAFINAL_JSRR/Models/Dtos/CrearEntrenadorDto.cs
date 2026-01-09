using System.ComponentModel.DataAnnotations;

namespace appEXAFINAL_JSRR.Models.Dtos
{
    public class CrearEntrenadorDto
    {
        [Required] 
        public string Nombre { get; set; }
        [Required] 
        public DateTime FechaContratacion { get; set; }
        [Required] 
        public decimal TarifaHora { get; set; }
    }
}
