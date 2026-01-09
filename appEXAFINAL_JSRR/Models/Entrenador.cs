using System.ComponentModel.DataAnnotations;

namespace appEXAFINAL_JSRR.Models
{
    public class Entrenador
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Nombre { get; set; } 

        [Required]
        public DateTime FechaContratacion { get; set; } 

        [Required]
        public decimal TarifaHora { get; set; } 
    }
}
