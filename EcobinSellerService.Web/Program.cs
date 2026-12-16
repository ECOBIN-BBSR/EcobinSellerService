
using EcobinSellerService.Application.Features;
using EcobinSellerService.Application.Interfaces.EmailInterfaces;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Infrastructure.Email;
using EcobinSellerService.Infrastructure.Persistance;
using EcobinSellerService.Infrastructure.Repositories;
using EcobinSellerService.Infrastructure.Services;
using EcobinSellerService.Web.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//serilog
builder.Services.AddSerilog((services, configuration) =>
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// CORS 
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Application handlers
builder.Services.AddScoped<IRegisterUserHandler, RegisterUserHandler>();
builder.Services.AddScoped<ILoginUserHandler, LoginUserHandler>();
builder.Services.AddScoped<IRefreshTokenUserHandler, RefreshUserTokenHandler>();
builder.Services.AddScoped<ILogoutUserHandler, LogoutUserHandler>();
builder.Services.AddScoped<IGetUserProfileHandler, GetUserProfileHandler>();
builder.Services.AddScoped<IGetAllCollectors, GetAllCollectors>();
builder.Services.AddScoped<IGetAllUsersHandler, GetAllUsersHandler>();
builder.Services.AddScoped<IGetUsersByIdsHandler,GetUsersByIdsHandler>();
builder.Services.AddScoped<IUpdateUserStatusHandler, UpdateUserStatusHandler>();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Database")));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<
    IUserRefreshTokenRepository,
    UserRefreshTokenRepository>();

// Infrastructure services
builder.Services.AddScoped<IPasswordHasher, PasswordHasherService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IUserRefreshTokenService, UserRefreshTokenService>();
builder.Services.AddTransient<IEmailService, SmtpEmailService>();

//exceptions
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Authentication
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

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!)),

            RoleClaimType = System.Security.Claims.ClaimTypes.Role,

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

//configure email
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

var app = builder.Build();

app.UseSerilogRequestLogging();

// Apply pending database migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();
}

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();