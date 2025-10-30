using AdminDashboardAPI.Services;
using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Interfaces;
using Al_QattawiPoultryAPI.Middlewares;
using Al_QattawiPoultryAPI.Models;
using Al_QattawiPoultryAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserMangerAPI.Extentions;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);



if (string.IsNullOrEmpty(builder.Configuration["Vapid:PublicKey"]))
{
    throw new Exception("VAPID keys are missing in appsettings.json!");
}

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();



builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
}); // Add Entity Framework


builder.Services.Configure<VapidSettings>(builder.Configuration.GetSection("Vapid"));

builder.Services.AddIdentity<UserMaing, IdentityRole>() // Add Identity
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddCustomJwtAuth(builder.Configuration); // Add custom JWT authentication

builder.Services.AddScoped<ISlider, Slider>();
builder.Services.AddScoped<IProtacted, Protacted>();
builder.Services.AddScoped<IService, Service>();
builder.Services.AddScoped<IContact, Contact>();
builder.Services.AddScoped<IOurBusiness, OurBusinees>();
builder.Services.AddScoped<PushSubscriptionRepository>();
builder.Services.AddScoped<NotificationService>();

builder.Services.AddSwaggerGenJtwAuth();

builder.Services.AddSingleton<GoogleAnalyticsService>();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowBlazor", policy =>
//    {
//        policy.AllowAnyOrigin() // ???? ????? Blazor
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJs", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



builder.Services.AddRazorPages(); // مهم

builder.Services.AddResponseCaching();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazor");
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=604800"); // ????? (????????)
    }
});

app.UseBlazorFrameworkFiles();
app.UseMiddleware<TimeRequestMiddlewares>();
app.UseResponseCaching();
app.UseCors("AllowNextJs"); // ← ضف هذه قبل app.MapControllers()

app.MapControllers();

//app.UseCors("AllowAll");
app.Run();
