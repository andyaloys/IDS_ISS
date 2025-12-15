using API;
using Contracts;
using DMFASEntities;
using Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using Services;
using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.OData.NewtonsoftJson;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Entities.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.UseSerilog((hostContext, services, configuration) => {
    configuration
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.WithClientIp()
            .Enrich.WithClientAgent()
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithEnvironmentName()
            .Enrich.WithProperty("AppName", "ISS")
            .Filter.ByExcluding(c=>c.Properties.Any(p=>p.Value.ToString().Contains("OPTIONS")))
            .WriteTo.Seq(Environment.GetEnvironmentVariable("SEQ_URL") ?? "http://10.216.164.201");
});

builder.Services.AddDbContext<DataContext>();
builder.Services.AddDbContext<DMFASContext>();
builder.Services.AddControllers().AddOData(
    options => options.EnableQueryFeatures()
    .AddRouteComponents(routePrefix: "odata",
        model: GetEdmModel())
)
    //.AddJsonOptions(options =>
    //{
    //    options.JsonSerializerOptions.PropertyNamingPolicy = null;
    //    //options.JsonSerializerOptions.cont
    //})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.PreserveReferencesHandling = PreserveReferencesHandling.None;
    })
    .AddODataNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.AllowAnyOrigin()
            .WithMethods("*")
            .AllowAnyHeader());
});

var settings = builder.Configuration.GetSection("Settings");
builder.Services.Configure<Settings>(settings);
var key = Encoding.ASCII.GetBytes(settings["Secret"]);
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = settings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = settings["Audience"],
                    ValidateLifetime = true,
                    //ClockSkew = TimeSpan.FromHours(2),
                    RequireExpirationTime = true
                };
            });

builder.Services.AddTransient<ICdsService, CdsService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddTransient<IProgramService, ProgramService>();
builder.Services.AddTransient<IProjectService, ProjectService>();
builder.Services.AddTransient<IProjectEAService, ProjectEAService>();
builder.Services.AddTransient<IProjectIAService, ProjectIAService>();
builder.Services.AddTransient<IProjectLokasiService, ProjectLokasiService>();
builder.Services.AddTransient<IProjectSectorService, ProjectSectorService>();
builder.Services.AddTransient<IProjectDanaService, ProjectDanaService>();
builder.Services.AddTransient<IProjectActivityService, ProjectActivityService>();
builder.Services.AddTransient<IProjectHistoryService, ProjectHistoryService>();
builder.Services.AddTransient<IBlueBookService, BlueBookService>();
builder.Services.AddTransient<IBlueBookProjectService, BlueBookProjectService>();
builder.Services.AddTransient<IGreenBookService, GreenBookService>();
builder.Services.AddTransient<IGreenBookProjectService, GreenBookProjectService>();
builder.Services.AddTransient<IDaftarKegiatanService, DaftarKegiatanService>();
builder.Services.AddTransient<IDaftarKegiatanProjectService, DaftarKegiatanProjectService>();
builder.Services.AddTransient<IPspService, PspService>();
builder.Services.AddTransient<IPspProjectService, PspProjectService>();
builder.Services.AddTransient<ISkpbjService, SkpbjService>();
builder.Services.AddTransient<ISkpbjProjectService, SkpbjProjectService>();
builder.Services.AddTransient<IProjectLoanService, ProjectLoanService>();
builder.Services.AddTransient<IPartisipanService, PartisipanService>();
builder.Services.AddTransient<IRawDataService, RawDataService>();

static IEdmModel GetEdmModel()
{
    ODataConventionModelBuilder modelBuilder = new ODataConventionModelBuilder();
    modelBuilder.EntitySet<KlausulPerjanjian>("klausulPerjanjianOdata");
    modelBuilder.EntitySet<KlausulPerjanjianTemp>("klausulPerjanjianTempOdata");

    return modelBuilder.GetEdmModel();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging(options =>
    options.EnrichDiagnosticContext = async (diagnosticContext, context) =>
    {
        diagnosticContext.Set("UserName", context.User.Identity.Name);
    }
);

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
