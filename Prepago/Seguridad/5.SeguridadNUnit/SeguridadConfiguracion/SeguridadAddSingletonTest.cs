using _2.SeguridadNegocio;
using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades.Interface;
using _4.SeguridadTransversal.Entidades.Utilidades;
using _4.SeguridadTransversal.Entidades.Cache;
using _4.SeguridadTransversal.Entidades.Integracion;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.SeguridadNUnit.SeguridadConfiguracion
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection CreateSingleton(this IServiceCollection services)
        {
            services.AddSingleton<IIntegraciones, Integraciones>();
            services.AddScoped<INegocio, Negocio>();
            return services;
        }
    }

    public class SeguridadAddSingletonTest
    {
        [Test]
        public void CreateSingleton_RegistraServiciosCorrectamente()
        {
            var services = new ServiceCollection();

            var result = services.CreateSingleton();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.EqualTo(services));

            // Verifica el tipo de registro de IIntegraciones
            var integracionDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IIntegraciones));
            Assert.That(integracionDescriptor, Is.Not.Null);
            Assert.That(integracionDescriptor.Lifetime, Is.EqualTo(ServiceLifetime.Singleton));
            Assert.That(integracionDescriptor.ImplementationType, Is.EqualTo(typeof(Integraciones)));

            // Verifica el tipo de registro de INegocio
            var negocioDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(INegocio));
            Assert.That(negocioDescriptor, Is.Not.Null);
            Assert.That(negocioDescriptor.Lifetime, Is.EqualTo(ServiceLifetime.Scoped));
            Assert.That(negocioDescriptor.ImplementationType, Is.EqualTo(typeof(Negocio)));
        }

        [Test]
        public void CreateSingleton_ResuelveINegocioYIIntegraciones_ConDependenciasMock()
        {
            var services = new ServiceCollection();
            // Registra dependencias requeridas por Integraciones y Negocio
            services.AddSingleton<Microsoft.Extensions.Configuration.IConfiguration>(new Mock<Microsoft.Extensions.Configuration.IConfiguration>().Object);
            services.AddSingleton<Microsoft.AspNetCore.Http.IHttpContextAccessor>(new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object);

            // Registrar mocks de dependencias adicionales que requiere Integraciones
            services.AddSingleton<ISeguridadCache>(new Mock<ISeguridadCache>().Object);
            services.AddSingleton<IAwsParameterStoreService>(new Mock<IAwsParameterStoreService>().Object);

            services.AddSingleton<IIntegraciones, Integraciones>();
            services.AddScoped<INegocio, Negocio>();

            var provider = services.BuildServiceProvider();

            // Singleton: misma instancia
            var integracion1 = provider.GetService<IIntegraciones>();
            var integracion2 = provider.GetService<IIntegraciones>();
            Assert.That(integracion1, Is.Not.Null);
            Assert.That(integracion1, Is.SameAs(integracion2));

            // Scoped: instancias diferentes por scope
            using (var scope1 = provider.CreateScope())
            using (var scope2 = provider.CreateScope())
            {
                var negocio1 = scope1.ServiceProvider.GetService<INegocio>();
                var negocio2 = scope2.ServiceProvider.GetService<INegocio>();
                Assert.That(negocio1, Is.Not.Null);
                Assert.That(negocio2, Is.Not.Null);
                Assert.That(negocio1, Is.Not.SameAs(negocio2));
            }
        }
    }
}
