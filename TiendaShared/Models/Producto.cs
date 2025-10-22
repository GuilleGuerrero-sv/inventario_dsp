using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TiendaShared.Models
{
    public class Producto
    {
        public int Id { get; set; }

        // ==============================================
        // Nombre del producto
        // ==============================================
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [CustomValidation(typeof(Producto), nameof(ValidarNombre))]
        public string Nombre { get; set; }

        // ==============================================
        // Precio del producto
        // ==============================================
        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 10000, ErrorMessage = "El precio debe ser entre 0.01 y 10000")]
        public decimal Precio { get; set; }

        // ==============================================
        // Stock del producto
        // ==============================================
        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        // ==============================================
        // Validación personalizada del nombre
        // ==============================================
        public static ValidationResult ValidarNombre(object value, ValidationContext context)
        {
            var nombre = value as string;

            // Validar si está vacío
            if (string.IsNullOrWhiteSpace(nombre))
                return new ValidationResult("El nombre es obligatorio.");

            // Validar que contenga al menos una letra
            if (!Regex.IsMatch(nombre, @"[A-Za-z]"))
                return new ValidationResult("El nombre debe contener al menos una letra.");

            return ValidationResult.Success;
        }
    }
}
