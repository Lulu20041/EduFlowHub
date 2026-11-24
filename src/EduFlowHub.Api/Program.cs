using EduFlowHub.Api.Infrastacture;
using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.Abstractions.Files;
using EduFlowHub.Application.Services;
using EduFlowHub.Application.Validators;
using EduFlowHub.Domain.Repository;
using EduFlowHub.Infrastracture;
using EduFlowHub.Infrastracture.Auth;
using EduFlowHub.Infrastracture.Files;
using EduFlowHub.Infrastracture.Logging;
using EduFlowHub.Infrastracture.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using FluentValidation;
using System.Security.Claims;
using System.Text;
using EduFlowHub.Application.Abstractions.Auth;
using EduFlowHub.Application.Services.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HubContext>(
    options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    );

using var log = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "EduFlowHub"));

builder.Services.Configure<FileStorageOptions>(
    builder.Configuration.GetSection(FileStorageOptions.SectionName));

builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() ?? new JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.Key)),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier,
        };
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();


builder.Services.AddScoped<LessonMaterialRepository>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<UserRepository>();

builder.Services.AddScoped<ILessonMaterialRepository>(sp =>
    new LoggingLessonMaterialRepository(
        sp.GetRequiredService<LessonMaterialRepository>(),
        sp.GetRequiredService<ILogger<LoggingLessonMaterialRepository>>()));

builder.Services.AddScoped<ICourseRepository>(sp =>
    new LoggingCourseRepository(
        sp.GetRequiredService<CourseRepository>(),
        sp.GetRequiredService<ILogger<LoggingCourseRepository>>()));

builder.Services.AddScoped<IUserRepository>(sp =>
    new LoggingUserRepository(
        sp.GetRequiredService<UserRepository>(),
        sp.GetRequiredService<ILogger<LoggingUserRepository>>()));


builder.Services.AddScoped<MaterialService>();

builder.Services.AddScoped<IMaterialService>(sp =>
    new LoggingMaterialService(
        sp.GetRequiredService<MaterialService>(),
        sp.GetRequiredService<ICurrentUser>(),
        sp.GetRequiredService<ILogger<LoggingMaterialService>>()));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<CourseService>();

builder.Services.AddScoped<ICourseService>(sp =>
    new LoggingCourseService(
        sp.GetRequiredService<CourseService>(),
        sp.GetRequiredService<ICurrentUser>(),
        sp.GetRequiredService<ILogger<LoggingCourseService>>()));

builder.Services.AddValidatorsFromAssemblyContaining<UploadMaterialRequestValidator>();

builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
       
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddJwtSwagger();

builder.Services.AddEndpointsApiExplorer();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HubContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<EduFlowHub.Api.Infrastacture.AppExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
