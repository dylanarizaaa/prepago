using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadTransversal
{
    public class SeguridadValPersonalizadasTest
    {
        public class DummyModel
        {
            public EnumTipoMovimiento TipoMovimiento { get; set; }

            [ValidacionesPersonalizadas.RequiredIfAttribute(nameof(TipoMovimiento), EnumTipoMovimiento.RecargaQR)]
            public string? CampoRequerido { get; set; }
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyNoCoincide_ValorNulo_DevuelveError()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP,
                CampoRequerido = null
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = (ValidationAttribute)Attribute.GetCustomAttribute(
                typeof(DummyModel).GetProperty(nameof(DummyModel.CampoRequerido))!,
                typeof(ValidacionesPersonalizadas.RequiredIfAttribute))!;

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ErrorMessage, Does.Contain("CampoRequerido"));
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyNoCoincide_ValorEnumCero_DevuelveError()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP,
                CampoRequerido = null
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = new ValidacionesPersonalizadas.RequiredIfAttribute(nameof(DummyModel.TipoMovimiento), EnumTipoMovimiento.RecargaPayZen);

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyCoincide_ValorNoNulo_DevuelveSuccess()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.RecargaQR,
                CampoRequerido = "valor"
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = (ValidationAttribute)Attribute.GetCustomAttribute(
                typeof(DummyModel).GetProperty(nameof(DummyModel.CampoRequerido))!,
                typeof(ValidacionesPersonalizadas.RequiredIfAttribute))!;

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.EqualTo(ValidationResult.Success));
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyNoExiste_NoLanzaExcepcion()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP,
                CampoRequerido = null
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = new ValidacionesPersonalizadas.RequiredIfAttribute("PropInexistente", EnumTipoMovimiento.RecargaQR);

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyCoincide_ValorNulo_DevuelveSuccess()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.RecargaQR,
                CampoRequerido = null
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = (ValidationAttribute)Attribute.GetCustomAttribute(
                typeof(DummyModel).GetProperty(nameof(DummyModel.CampoRequerido))!,
                typeof(ValidacionesPersonalizadas.RequiredIfAttribute))!;

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.EqualTo(ValidationResult.Success));
        }

        [Test]
        public void RequiredIfAttribute_OtherPropertyNoCoincide_ValorNoNulo_DevuelveSuccess()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP,
                CampoRequerido = "valor"
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = (ValidationAttribute)Attribute.GetCustomAttribute(
                typeof(DummyModel).GetProperty(nameof(DummyModel.CampoRequerido))!,
                typeof(ValidacionesPersonalizadas.RequiredIfAttribute))!;

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result, Is.EqualTo(ValidationResult.Success));
        }

        [Test]
        public void RequiredIfAttribute_ErrorMessagePersonalizado()
        {
            var model = new DummyModel
            {
                TipoMovimiento = EnumTipoMovimiento.PagoGuiaAPP,
                CampoRequerido = null
            };
            var context = new ValidationContext(model) { MemberName = nameof(DummyModel.CampoRequerido) };
            var attr = new ValidacionesPersonalizadas.RequiredIfAttribute(nameof(DummyModel.TipoMovimiento), EnumTipoMovimiento.RecargaPayZen)
            {
                ErrorMessage = "Mensaje personalizado"
            };

            var result = attr.GetValidationResult(model.CampoRequerido, context);

            Assert.That(result!.ErrorMessage, Is.EqualTo("Mensaje personalizado"));
        }
    }
}
