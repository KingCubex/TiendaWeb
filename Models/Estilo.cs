using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models
{
    public class Estilo
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage ="Ingresa el Nombre del Estilo")]
        [Display(Name ="Estilo Nombre")]
        public string nombre { get; set; }
    }
}
