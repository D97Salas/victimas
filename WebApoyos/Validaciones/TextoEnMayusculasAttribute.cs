using System.ComponentModel.DataAnnotations;

namespace WebApoyos.Validaciones
{
    public class TextoEnMayusculasAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var textoEnMayuscula = value.ToString().ToUpper();

            if (textoEnMayuscula != value.ToString())
            {
                return new ValidationResult("El texto debe estar escrito usando mayúsculas!");
            }

            return ValidationResult.Success;
        }
    }
}
