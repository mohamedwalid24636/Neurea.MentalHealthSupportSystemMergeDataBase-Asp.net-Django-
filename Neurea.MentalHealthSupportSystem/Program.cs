
using Domain.RepositoriesAbstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Persistanse.Data.DbContexts;
using Persistence.Repositories;
using Persistence.Repostories;
using Service;
using Service.Abstraction;
using Services;
using Shared.ErrorModels;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;
public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        #region ServiceContainer 


        builder.Services.AddControllers();
        //builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();


        /*==========================*/


        /* Identity DbContext Service */

        builder.Services.AddDbContext<DjangoNeureaTestContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DjangoConnection"));
        });




        builder.Services.AddAutoMapper(typeof(AssemblyReference).Assembly);





        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IAttachmentService, AttachmentService>();

        builder.Services.AddScoped<IApiSessionService, ApiSessionService>();
        builder.Services.AddScoped<IApiSessionRepository, ApiSessionRepository>();

        builder.Services.AddScoped<IApiUserService, ApiUserService>();
        builder.Services.AddScoped<IApiUserRepository, ApiUserRepository>();


        builder.Services.AddScoped<IApiAvailabilitySlotService, ApiAvailabilitySlotService>();
        builder.Services.AddScoped<IApiAvailabilitySlotRepository, ApiAvailabilitySlotRepository>();

        builder.Services.AddScoped<IApiTherapistProfileService, ApiTherapistProfileService>();
        builder.Services.AddScoped<IApiTherapistProfileRepository, ApiTherapistProfileRepository>();

        builder.Services.AddScoped<IApiBlogPostService, ApiBlogPostService>();
        builder.Services.AddScoped<IApiBlogPostRepository, ApiBlogPostRepository>();

        builder.Services.AddScoped<IApiReportService, ApiReportService>();
        builder.Services.AddScoped<IApiReportRepository, ApiReportRepository>();

        builder.Services.AddScoped<IApiPaymentService, ApiPaymentService>();
        builder.Services.AddScoped<IApiPaymentRepository, ApiPaymentRepository>();

        builder.Services.AddScoped<IApiMedicineService, ApiMedicineService>();
        builder.Services.AddScoped<IApiMedicineRepository, ApiMedicineRepository>();

        builder.Services.AddScoped<IApiAdminService, ApiAdminService>();
        builder.Services.AddScoped<IApiAdminRepository, ApiAdminRepository>();

        builder.Services.AddHttpClient<IDjangoAuthService, DjangoAuthService>();

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Therapist", policy =>
                policy.RequireClaim("role", "therapist"));

            options.AddPolicy("Admin", policy =>
                policy.RequireClaim("role", "admin"));
        });

        /*Validate JWT Return Token */
        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        builder.Services.AddAuthentication(Config =>
        {    
            Config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;    // Bearer ==> Set Values To Authentication Schema & Authentication Challenge instead Of Cookies Schema
            Config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(Options =>
        {
            Options.MapInboundClaims = false;
            Options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = false,
                ValidIssuer = builder.Configuration["JWTOptions:Issuer"],

                ValidateAudience = false,
                ValidAudience = builder.Configuration["JWTOptions:Audience"],

                ValidateLifetime = true,      // Validate Token Expiration Time


                ValidateIssuerSigningKey = true,    // Secret Key Validation  !    ذه اااهم   حاجه  ذه اللي بيعمل ال مقارنة الحقيقية 
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:DjangoSecretKey"])),
                ClockSkew = TimeSpan.Zero, // مهم 🔥
                RoleClaimType = "role"
            };
        });


        // ==============================================================





        /*AddSwaggger Jwt Token Configurations  */
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.CustomSchemaIds(type => type.FullName); // Fix for schemaId collision (e.g., Domain.Models.Status and Shared.Enums.Status)

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer {token}'"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                    new List<string>()
                }
            });

        });


        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });


        //#region Bad Reuest Validation Error Configuration

        //builder.Services.Configure<ApiBehaviorOptions>((Config) =>
        //{
        //    Config.InvalidModelStateResponseFactory = (Context) =>
        //    {
        //        var Errors = Context.ModelState.Where(M => M.Value.Errors.Any())
        //        .Select(M => new ValidationError()
        //        {
        //            Field = M.Key,
        //            Errors = M.Value.Errors.Select(E => E.ErrorMessage)
        //        });
        //        var Response = new ValidationErrorToReturn()
        //        {
        //            ValidationErrors = Errors
        //        };


        //        return new BadRequestObjectResult(Response);
        //    };

        //});
        //#endregion


        builder.Services.Configure<ApiBehaviorOptions>(config =>
        {
            config.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new ValidationError
                    {
                        Field = CleanFieldName(x.Key),

                        Errors = x.Value.Errors.Select(e =>
                        {
                            // DateOnly / JSON parsing errors
                            if (e.ErrorMessage.Contains("could not be converted"))
                            {
                                return "Invalid value format.";
                            }

                            return string.IsNullOrWhiteSpace(e.ErrorMessage)
                                ? "Invalid input."
                                : e.ErrorMessage;
                        })
                    });

                var response = new ValidationErrorToReturn
                {
                    StatusCode = 400,
                    Message = "Validation Failed",
                    ValidationErrors = errors
                };

                return new BadRequestObjectResult(response);
            };
        });

        #endregion
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.MapGet("/", () => Results.Redirect("/swagger/index.html"));

        app.UseSwagger();
        app.UseSwaggerUI(Options =>
        {
            Options.ConfigObject = new ConfigObject()
            {
                DisplayRequestDuration = true,               // Show Duration of Request in Swagger UI

            };

            Options.DocumentTitle = "E-Commerse API Documentation";          // Change Title of Swagger UI Page
            Options.JsonSerializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,              // لما ييجي يحول ملفات ال Json خليه يستخذم ال Camelcase 
            };
            Options.DocExpansion(DocExpansion.None);        // List , Full , None  ===> To Expand EndPOints n Swagger UI

            Options.EnableFilter();                          // Filer Displayed Controllers in Swagger UI

            Options.EnablePersistAuthorization();              // Show Token Box ظهر البوكس بس البيوكس نفسه مش شغال 
                                                               // then Apply two Services 
                                                               // AddSecurityDefinition & AddSecurityRequirement in ServicesRegistration Class in AddSwaggerGen() 

        });

        if (app.Environment.IsDevelopment())
        {
            //app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseStaticFiles();

        // لازم تكتبهم
        app.UseAuthentication();
        app.UseAuthorization();
        // ------------
        app.MapControllers();

        app.Run();
    }

    static string CleanFieldName(string field)
    {
        if (field.StartsWith("$."))
            field = field.Substring(2);

        if (field == "dto")
            return "requestBody";

        return field;
    }
}



#region ServiceContainer 

#endregion




// Installed Packages:
// 1- Microsoft.EntityFrameworkCore.SqlServer  in Persistence Layer & Domain Layer







//Swashbuckle.AspNetCore