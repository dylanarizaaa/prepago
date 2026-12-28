using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using _6.CajaInterTransversal.Seguridad;

namespace _7.CajaInterNUnit.CajaInterSeguridad
{
    public class ValidarQueryEstrictaAttributeTest
    {
        private ValidarQueryEstrictaAttribute _filter;

        [SetUp]
        public void Setup()
        {
            _filter = new ValidarQueryEstrictaAttribute();
        }

        private ActionExecutingContext CrearContexto(string queryString)
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Request.QueryString = new QueryString(queryString);

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor()
            );

            return new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new Mock<Controller>().Object
            );
        }

        [Test]
        public void OnActionExecuting_QueryValidaNumerica_PermiteContinuar()
        {
            var context = CrearContexto("?anio=2026");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.Null);
        }

        [Test]
        public void OnActionExecuting_SinQueryString_PermiteContinuar()
        {
            var context = CrearContexto(string.Empty);

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.Null);
        }

        [Test]
        public void OnActionExecuting_MultiplesParametrosValidos_PermiteContinuar()
        {
            var context = CrearContexto("?anio=2026&periodo=1&activo=true");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.Null);
        }

        [Test]
        public void OnActionExecuting_QueryConUrlEncode_RetornaBadRequest()
        {
            var context = CrearContexto("?anio=%32%30%32%36");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = context.Result as BadRequestObjectResult;
            Assert.That(badRequest?.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(badRequest?.Value?.ToString(), Does.Contain("error = True"));
            Assert.That(badRequest?.Value?.ToString(), Does.Contain("Caracteres o codificación no permitidos en los parámetros de consulta."));
        }

        [Test]
        public void OnActionExecuting_QueryConHexadecimalMinuscula_RetornaBadRequest()
        {
            var context = CrearContexto("?anio=0x7ea");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = context.Result as BadRequestObjectResult;
            Assert.That(badRequest?.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
        }

        [Test]
        public void OnActionExecuting_QueryConHexadecimalMayuscula_RetornaBadRequest()
        {
            var context = CrearContexto("?anio=0X7EA");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequest = context.Result as BadRequestObjectResult;
            Assert.That(badRequest?.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
        }

        [Test]
        public void OnActionExecuting_SegundoParametroConHexadecimal_RetornaBadRequest()
        {
            var context = CrearContexto("?mes=10&anio=0x7EA");

            _filter.OnActionExecuting(context);

            Assert.That(context.Result, Is.InstanceOf<BadRequestObjectResult>());
        }
    }
}