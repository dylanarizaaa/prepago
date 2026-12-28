using _5.SaldosConfiguracion.Singleton;
using _6.SaldosTransversal.Cache;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Extensiones;
using _6.SaldosTransversal.Integracion;
using Amazon.CloudWatchLogs;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SimpleSystemsManagement;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Keycloak
AppConfiguracion appConfig = builder.Services.AddAppConfiguration(builder.Configuration);
builder.Services.AddSeguridadKeycloak(appConfig);

string? awsRegion = builder.Configuration["AWS:Region"];
AWSOptions awsOptions = new()
{
    Region = Amazon.RegionEndpoint.GetBySystemName(awsRegion ?? "us-east-1")
};

#if DEBUG
awsOptions.Profile = "ReadOnlyAccess-792572687504";
#endif

builder.Services.AddDefaultAWSOptions(awsOptions);

builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();
builder.Services.AddAWSService<IAmazonCloudWatchLogs>();
builder.Services.AddSingleton<IAwsParameterStoreService, AwsParameterStoreService>();
builder.Services.AddSingleton<ISaldosCache, SaldosCache>();

AddSingleton.CreateSingleton(builder.Services);

await ConexionDbBuilder.ConfigurarConexionDbMysql(builder.Services, builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(options =>
 options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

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

app.UseAuthorization();

app.MapControllers();

app.Run();