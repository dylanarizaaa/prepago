using _5.DescuentoConfiguracion.Exception;
using _5.DescuentoConfiguracion.Singleton;
using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Extensiones;
using _6.DescuentoTransversal.Integracion;
using _6.DescuentoTransversal.Interface;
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
    DefaultClientConfig = { Timeout = TimeSpan.FromSeconds(5), MaxErrorRetry = 2 }
};

#if DEBUG
Environment.SetEnvironmentVariable("AWS_PROFILE", "inter-ps-global-read-only-792572687504");
Environment.SetEnvironmentVariable("AWS_REGION", "us-east-1");
#endif

builder.Services.AddDefaultAWSOptions(awsOptions);
builder.Services.AddSingleton<IDescuentosCache, DescuentosCache>();
builder.Services.AddSingleton<IAwsParameterStoreService, AwsParameterStoreService>();
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();

AddSingleton.CreateSingleton(builder.Services);

// Inyectar las conexiones de base de datos cifradas desde AWS Parameter Store
await ConexionDbBuilder.ConfigurarConexionDbMysql(builder.Services, builder.Configuration);
await ConexionDbBuilder.ConfigurarConexionRedis(builder.Services, builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

// Pipeline de HTTP
app.UseCors(options =>
{
    options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
});

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.MapControllers();

app.Run();