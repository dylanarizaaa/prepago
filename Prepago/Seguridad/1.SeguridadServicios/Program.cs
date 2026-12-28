using _3.SeguridadConfiguracion.Singleton;
using _3.SeguridadConfiguracion.Verificacion;
using _4.SeguridadTransversal.Entidades.Cache;
using _4.SeguridadTransversal.Entidades.Integracion;
using Amazon.CloudWatchLogs;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SimpleSystemsManagement;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

Console.WriteLine("Iniciando el servicio de seguridad...");

builder.Configuration.AddJsonFile("appsettings.json");

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

string? awsRegion = builder.Configuration["AWS:Region"];
AWSOptions awsOptions = new()
{
    Region = Amazon.RegionEndpoint.GetBySystemName(awsRegion ?? "us-east-1")
};

#if DEBUG
awsOptions.Profile = "792572687504_old-permisos-temporal-lectura";
#endif

// Inyectar opciones de AWS por defecto
builder.Services.AddDefaultAWSOptions(awsOptions);

builder.Services.AddAWSService<IAmazonCloudWatchLogs>();
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();


builder.Services.AddSingleton<ISeguridadCache, SeguridadCache>();
builder.Services.AddSingleton<IAwsParameterStoreService, AwsParameterStoreService>();

AddSingleton.CreateSingleton(builder.Services);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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

app.UseMiddleware<VerificacionTokenMiddleware>();

//app.UseAuthorization();

//app.UseMiddleware<ErrorHandlerMiddleware>();

app.MapControllers();

app.Run();