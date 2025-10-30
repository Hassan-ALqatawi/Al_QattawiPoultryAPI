using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace UserMangerAPI.Extentions
{
    public static class CustomJwtAuthExtention
    {
         
        public static void AddCustomJwtAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var key = Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]); // Get the key from appsettings.json

            services.AddAuthentication(o=>
            {

                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // Set the default authentication scheme
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // Set the default challenge scheme
                o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme; // Set the default scheme

            }) // Add authentication
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true, 
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    }; // Set the token validation parameters
                });
        }


        public static void AddSwaggerGenJtwAuth(this IServiceCollection services) // Add SwaggerGen JWT authentication
        {
            services.AddSwaggerGen(o =>
            {
                o.SwaggerDoc("v1",
                    new OpenApiInfo() 
                    {
                        Title = "UserMangerAPI",
                        Version = "v1",
                        Description = "Hassan Al_Qatawi",
                        Contact = new OpenApiContact() 
                        {
                            Name = "Hassan Al_Qatawi",
                            Email = "alqatawih@gmail.com",

                        } 

                    }); // Add the Swagger documentation

                o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                }); // Add the security definition

                o.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme()
                        {
                            Reference = new OpenApiReference()
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Name = "Bearer",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                }); // Add the security requirement
            });
            
               
        }

    }
}
