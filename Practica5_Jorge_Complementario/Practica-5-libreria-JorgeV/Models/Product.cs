using System.ComponentModel.DataAnnotations;

namespace Practica_5_libreria_JorgeV.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre del Producto")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 10000.00, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, 5000, ErrorMessage = "El stock no puede ser negativo")]
        [Display(Name = "Inventario")]
        public int Stock { get; set; }
    }
}
