using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica_5_libreria_JorgeV.Models
{
    public class Libreria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del libro es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Título del Libro")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio")]
        [StringLength(100)]
        public string Autor { get; set; }

        [Required(ErrorMessage = "La editorial es obligatoria")]
        [StringLength(50)]
        public string Editorial { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 999.99, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, 1000, ErrorMessage = "El stock no puede ser negativo")]
        [Display(Name = "Unidades disponibles")]
        public int Stock { get; set; }

        [StringLength(30)]
        public string Categoria { get; set; }
    }
}