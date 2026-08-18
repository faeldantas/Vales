using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using Vales.API.Authorization;
using Vales.API.Middleware;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Security;
using Vales.Application.Interfaces.Services;
using Vales.Application.Services;
using Vales.Infrastructure.Audit;
using Vales.Infrastructure.Persistence.Context;
using Vales.Infrastructure.Persistence.Repositories;
using Vales.Infrastructure.Persistence.Seed;
using Vales.Infrastructure.Security;

// ─── Serilog: Configuração antecipada (bootstrap) ───────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "Vales.API")
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/vales-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando Vales.API...");

    var builder = WebApplication.CreateBuilder(args);

    // ─── Serilog: Integração com o host ASP.NET Core ─────────────────────────
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "Vales.API")
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(
            path: "logs/vales-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"));

    // 1. Database Configuration
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<ValesDbContext>(options =>
    {
        options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.MigrationsAssembly(typeof(ValesDbContext).Assembly.FullName);
        });
    });

    // 2. Security & JWT Configuration
    var jwtSecret = builder.Configuration["Jwt:SecretKey"]
        ?? "ValesSuperSecretKeyForDevelopmentPurposes2026!MustBeAtLeast32BytesLong";
    var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ValesAPI";
    var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ValesFrontend";

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "role",
            NameClaimType = "unique_name"
        };
    });

    // 3. Policy-Based Authorization
    builder.Services.AddValesAuthorization();

    // 4. Dependency Injection — Infrastructure & Security
    builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
    builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
    builder.Services.AddScoped<IAuditService, AuditService>();

    // Repositories
    builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IVoucherRepository, VoucherRepository>();
    builder.Services.AddScoped<IClosingRepository, ClosingRepository>();
    builder.Services.AddScoped<ITableRepository, TableRepository>();
    builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

    // Application Services
    builder.Services.AddScoped<IEmployeeService, EmployeeService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IVoucherService, VoucherService>();
    builder.Services.AddScoped<IClosingService, ClosingService>();
    builder.Services.AddScoped<IDashboardService, DashboardService>();
    builder.Services.AddScoped<IReservationService, ReservationService>();

    // 5. CORS Configuration for Frontend (local dev + Docker)
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins(
                    "http://localhost:5173",
                    "http://localhost:3000",
                    "http://localhost:7123",
                    "http://127.0.0.1:5173",
                    "http://127.0.0.1:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    // Health Check for Docker healthcheck probe
    builder.Services.AddHealthChecks();

    // 6. Controllers & JSON Options
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        });

    // 7. Swagger / OpenAPI Configuration with Bearer Authentication
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Sistema Vales API",
            Version = "v1",
            Description = "API REST corporativa para gerenciamento de vales, limites de funcionários e fechamento de folha."
        });

        var securityScheme = new OpenApiSecurityScheme
        {
            Description = "Autenticação JWT usando o cabeçalho Authorization. Exemplo: 'Bearer {seu_token_aqui}'",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT"
        };

        c.AddSecurityDefinition("Bearer", securityScheme);

        c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference("Bearer"),
                new List<string>()
            }
        });
    });

    var app = builder.Build();

    // 8. Auto Database Migration & Seeding on Startup
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<ValesDbContext>();
            var passwordHasher = services.GetRequiredService<IPasswordHasher>();

            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }
            await DatabaseSeeder.SeedAsync(context, passwordHasher);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Erro fatal durante migrations ou seed inicial do banco de dados.");
        }
    }

    // 9. Middleware Pipeline
    // IMPORTANTE: Serilog deve vir ANTES do exception handler para logar o status
    // HTTP correto (ex: 401) e não a exceção bruta (500)
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} respondido {StatusCode} em {Elapsed:0.0000} ms";
        options.GetLevel = (httpContext, elapsed, ex) => ex != null
            ? LogEventLevel.Error
            : httpContext.Response.StatusCode >= 500
                ? LogEventLevel.Error
                : httpContext.Response.StatusCode >= 400
                    ? LogEventLevel.Warning
                    : LogEventLevel.Information;
    });

    // Exception handler DEPOIS do Serilog: captura exceções e define o status correto
    // que o Serilog acima irá registrar
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

    // Swagger disponível em todos os ambientes
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sistema Vales API v1");
    });

    app.UseCors("AllowFrontend");

    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    app.UseAuthentication();
    app.UseAuthorization();

    // Endpoint de health check para Docker e load balancers
    app.MapHealthChecks("/health").AllowAnonymous();

    app.MapControllers();

    Log.Information("Vales.API iniciada e pronta para receber requisições.");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Vales.API encerrou inesperadamente.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
