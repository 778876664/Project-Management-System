//using Microsoft.EntityFrameworkCore;
//using ProjectManagementSystem.Infrastructure.DbContexts;

//var builder = WebApplication.CreateBuilder(args);



//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();








//using Autofac;
//using Autofac.Extensions.DependencyInjection;
using Autofac;

using Autofac.Extensions.DependencyInjection;
using DinkToPdf;
using DinkToPdf.Contracts;

using Microsoft.OpenApi.Models;
using ProjectManagementSystem.Application.Extensions;
using ProjectManagementSystem.Infrastructure.Extensions;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddApplication();

builder.Services.AddControllers();

builder.Services.AddAuthorization();

var configration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddPresistence(configration);


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Logix API",
        Version = "v1",
        Description = " API Services.",
        Contact = new OpenApiContact
        {
            Name = "Logix Contact"
        },
    });

    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// Call ConfigureContainer on the Host sub property 
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{

    // ================= Application =======================
    builder.RegisterModule(new ProjectManagementSystem.Application.DI.MainModule());

    // ====================== Infrastrucure ==========================
    builder.RegisterModule(new ProjectManagementSystem.Infrastructure.DI.MainModule());
});


// ================== Helpers Registeration ===================================

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));


// ==================Application Layer Helpers Registeration ===================================



builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Warning;
    options.IncludeScopes = true;
});
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseCors(x => x
       .AllowAnyOrigin()
       .AllowAnyMethod()
       .AllowAnyHeader());
    app.UseDeveloperExceptionPage();

    //app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseCors(x => x
       .AllowAnyOrigin()
       .AllowAnyMethod()
       .AllowAnyHeader());

    //app.UseSwagger();
    //app.UseSwaggerUI();
    app.UseExceptionHandler("/Home/Error");

}
app.UseStaticFiles();

app.UseRouting();
//app.UseSession();
app.UseSwagger();
app.UseSwaggerUI();
//app.UseMiddleware<SessionMiddleware>();
app.UseAuthentication();
//app.UseCookiePolicy();
app.UseAuthorization();
app.UseRequestLocalization();
app.MapControllerRoute(
    name: "MyArea",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();
app.Run();
