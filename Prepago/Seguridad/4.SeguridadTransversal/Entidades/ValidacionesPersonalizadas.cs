using _4.SeguridadTransversal.Entidades.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _4.SeguridadTransversal.Entidades
{
    public class ValidacionesPersonalizadas
    {
        public class RequiredIfTipoMovimientoAttribute : ValidationAttribute
        {
            private readonly EnumTipoMovimiento _requiredValue;

            public RequiredIfTipoMovimientoAttribute(EnumTipoMovimiento requiredValue)
            {
                _requiredValue = requiredValue;
            }
        }

        [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
        public class RequiredIfAttribute : ValidationAttribute
        {
            private readonly string _otherProperty;
            private readonly object _desiredValue;

            public RequiredIfAttribute(string otherProperty, object desiredValue)
            {
                _otherProperty = otherProperty;
                _desiredValue = desiredValue;
            }

            protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
            {
                object? otherPropertyValue = validationContext.ObjectInstance.GetType()
                    .GetProperty(_otherProperty)?
                    .GetValue(validationContext.ObjectInstance);

                if (otherPropertyValue == null || !otherPropertyValue.Equals(_desiredValue))
                {
                    if (value == null || (value is Enum && (short)value == 0)) // Verifica si el valor es nulo o 0 para Enum
                    {
                        return new ValidationResult(ErrorMessage ?? $"El campo {validationContext.DisplayName} es requerido y diferente a cero");
                    }
                }

                return ValidationResult.Success;
            }
        }
    }
}
