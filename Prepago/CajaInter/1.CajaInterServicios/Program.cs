using _5.CajaInterConfiguracion.Exception;
using _5.CajaInterConfiguracion.Singleton;
using _6.CajaInterTransversal.Cache;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Extensiones;
using _6.CajaInterTransversal.Integracion;
using Amazon;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SimpleSystemsManagement;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

//Keycloak
AppConfiguracion appConfig = builder.Services.AddAppConfiguration(builder.Configuration);
builder.Services.AddSeguridadKeycloak(appConfig);

string? awsRegion = builder.Configuration["AWS:Region"];

AWSOptions awsOptions = new()
{
    Region = RegionEndpoint.GetBySystemName(awsRegion ?? "us-east-1"),
};
#if DEBUG
Environment.SetEnvironmentVariable("AWS_PROFILE", "app-prepago-dev-lt");
Environment.SetEnvironmentVariable("AWS_REGION", "us-east-1");
#endif

builder.Services.AddDefaultAWSOptions(awsOptions);
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();
builder.Services.AddSingleton<ICajaInterCache, CajaInterCache>();
builder.Services.AddSingleton<IAwsParameterStoreService, AwsParameterStoreService>();

AddSingleton.CreateSingleton(builder.Services, builder.Configuration);

// Inyectar la conexin de base de datos
await ConexionDbBuilder.ConfigurarConexionDbMysql(builder.Services, builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

app.UseCors(options =>
{
    options.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
});

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();