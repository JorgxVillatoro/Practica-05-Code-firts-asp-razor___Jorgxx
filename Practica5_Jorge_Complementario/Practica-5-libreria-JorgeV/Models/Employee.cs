using System.ComponentModel.DataAnnotations;

namespace Practica_5_libreria_JorgeV.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; } = default!;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Apellido")]
        public string LastName { get; set; } = default!;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "El puesto es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Puesto/Cargo")]
        public string Position { get; set; } = default!;

        [Required(ErrorMessage = "El sueldo es obligatorio")]
        [Range(365.00, 5000.00, ErrorMessage = "El sueldo debe ser igual o mayor al mínimo")]
        [Display(Name = "Sueldo")]
        public decimal Salary { get; set; }
    }
}
