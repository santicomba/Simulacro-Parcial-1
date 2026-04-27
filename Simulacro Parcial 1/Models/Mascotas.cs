using System.ComponentModel.DataAnnotations;

namespace Simulacro_Parcial_1.Models
{
    public class Mascotas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo NOMBRE obligatorio")]
        [Display(Name = "Nombre de la mascota")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo ESPECIE obligatorio")]
        [Display(Name = "Especie de la mascota")]
        public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo EDAD obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "Edad igual o mayor a 0")]
        [Display(Name = "Edad de la mascota")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "Campo NOMBRE DUEÑO obligatorio")]
        [Display(Name = "Nombre del dueño")]
        public string NombreDuenio { get; set; } = string.Empty;
    }
}
