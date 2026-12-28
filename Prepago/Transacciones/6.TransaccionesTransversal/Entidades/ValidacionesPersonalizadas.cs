using _6.TransaccionesTransversal.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _6.TransaccionesTransversal.Entidades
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

            protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
            {
                RequestMovimiento request = (RequestMovimiento)validationContext.ObjectInstance;

                if (request.TipoMovimiento == _requiredValue)
                {
                    switch (value)
                    {
                        case null:
                        case long v when v == 0:
                            return new ValidationResult(ErrorMessage);
                    }
                }

                return ValidationResult.Success;
            }
        }

        public class RequiredIfTipoDocumentoAttribute : ValidationAttribute
        {
            private readonly EnumTipoDocumento _requiredValue;

            public RequiredIfTipoDocumentoAttribute(EnumTipoDocumento requiredValue)
            {
                _requiredValue = requiredValue;
            }

            protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
            {
                RequestClientePrepago request = (RequestClientePrepago)validationContext.ObjectInstance;

                if (request.TipoDocumento == _requiredValue)
                {
                    switch (value)
                    {
                        case null:
                        case long v when v == 0:
                        case "":
                            return new ValidationResult(ErrorMessage);
                    }
                }

                return ValidationResult.Success;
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
