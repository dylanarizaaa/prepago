using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SimpleSystemsManagement;
using _5.DescuentoConfiguracion.Singleton;
using _5.TransaccionesConfiguracion.Singleton;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Seguridad;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Extensiones;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

//Keycloak
AppConfiguracion appConfig = builder.Services.AddAppConfiguration(builder.Configuration);
builder.Services.AddSeguridadKeycloak(appConfig);

string? awsRegion = builder.Configuration["AWS:Region"];
AWSOptions awsOptions = new()
{
    Region = RegionEndpoint.GetBySystemName(awsRegion ?? "us-east-1")
};

#if DEBUG
awsOptions.Profile = "PrepagoDev";
#endif

builder.Services.AddDefaultAWSOptions(awsOptions);
builder.Services.AddSingleton<ITransferenciaCache, TransferenciaCache>();
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();
builder.Services.AddSingleton<IAmazonCloudWatchLogs, AmazonCloudWatchLogsClient>();
builder.Services.AddSingleton<IAwsParameterStoreService, AwsParameterStoreService>();
AddSingleton.CreateSingleton(builder.Services);

// Inyectar conexion prepago
await ConexionDbBuilder.ConfigurarConexionDbMysql(builder.Services, builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

app.UseCors(options =>
{
    options.AllowAnyOrigin() // Esto permite solicitudes desde cualquier origen
           .AllowAnyMethod()
           .AllowAnyHeader();
});

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

//app.UseMiddleware<ErrorHandlerMiddleware>();
//app.UseMiddleware<CloudWatchLoggingMiddleware>();

app.MapControllers();

app.Run();

