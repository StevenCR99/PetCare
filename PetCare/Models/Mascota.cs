using System.ComponentModel.DataAnnotations;
using System;

namespace PetCare.Models
{
    public class FechaFutura : ValidationAttribute
    {
        public FechaFutura()
        {
            ErrorMessage = "La fecha no puede ser futura";
        }

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime fecha)
            {
                if (fecha > DateTime.Today)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success!;
        }
    }
    public class Mascota
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MinLength(2, ErrorMessage = "Como mínimo debe tener 2 caracteres")]
        public string NombreMascota { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especie es campo obligatorio")]
        public string EspecieMascota { set; get; } = string.Empty;

        [Range(0, 25, ErrorMessage = "Edad debe estar entre 0 y 25 años")]
        public int EdadMascota { get; set; }

        [MinLength(3, ErrorMessage = "Nombre debe tener mínimo 3 caracteres")]
        [Required(ErrorMessage = "El nombre del dueño es obligatorio")]
        public string NombreDueño { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Formato inválido")]
        public string? Telefono { get; set; }

        [DataType(DataType.Date)]
        [FechaFutura(ErrorMessage = "La fecha de ingreso no puede ser futura")]
        public DateTime Ingreso { get; set; }
    }
}
