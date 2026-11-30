
using Api.BackgroundJobs;
using Api.Security;
using Application.Interfaces;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Application.Services;
using Infrastructure.AI;
using Infrastructure;
using Infrastructure.Security;
using Infrastructure.Integrations;
using Application.Integrations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Configuration section 'Jwt' is missing.");

if (string.IsNullOrWhiteSpace(jwtOptions.Key) || jwtOptions.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key must be set and at least 32 characters long.");

builder.Services.AddSingleton(jwtOptions);
builder.Services.AddInfrastructure(connectionString);

// External integrations.
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Integrations:Smtp"));
builder.Services.Configure<TwilioOptions>(builder.Configuration.GetSection("Integrations:Twilio"));
builder.Services.Configure<MappingOptions>(builder.Configuration.GetSection("Integrations:Mapping"));

builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddHttpClient<ISmsSender, TwilioSmsSender>();
builder.Services.AddHttpClient<IGeocodingProvider, NominatimGeocodingProvider>();
builder.Services.AddHttpClient<IWeatherProvider, OpenMeteoWeatherProvider>();

// Application services.
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AssistanceRequestService>();
builder.Services.AddScoped<AiReviewService>();
builder.Services.AddScoped<AllocationService>();
builder.Services.AddScoped<AdminUserService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddHostedService<OutboxWorker>();

// Crisis event management.
builder.Services.AddScoped<CrisisEventService>();
builder.Services.AddScoped<OrganisationService>();
builder.Services.AddScoped<Phase3ManagementService>();
builder.Services.AddScoped<VolunteerService>();
builder.Services.AddScoped<DonationService>();
builder.Services.AddScoped<Phase6DecisionSupportService>();

// Standardized API error responses.
builder.Services.AddProblemDetails();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problemDetails = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Detail = "Check the errors property for details.",
            Instance = context.HttpContext.Request.Path
        };

        return new BadRequestObjectResult(problemDetails);
    };
});

// JWT authentication.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        // Re-check account status and role on every authenticated request.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;
                var subject = principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (!Guid.TryParse(subject, out var userId) || principal is null)
                {
                    context.Fail("The access token does not contain a valid user identifier.");
                    return;
                }

                var users = context.HttpContext.RequestServices
                    .GetRequiredService<IUserRepository>();

                var user = await users.GetByIdAsync(userId);

                if (user is null || !user.IsActive)
                {
                    context.Fail("The account is inactive or no longer exists.");
                    return;
                }

                if (principal.Identity is not ClaimsIdentity identity)
                {
                    context.Fail("The access token identity is invalid.");
                    return;
                }

                foreach (var roleClaim in identity.FindAll("role").ToList())
                    identity.RemoveClaim(roleClaim);

                foreach (var roleClaim in identity.FindAll(ClaimTypes.Role).ToList())
                    identity.RemoveClaim(roleClaim);

                identity.AddClaim(new Claim("role", user.Role.ToString()));
            }
        };
    });

builder.Services.AddAuthorization(SecurityPolicies.Configure);

// Rate limiting.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 120,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
});

// Controllers and JSON settings.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// CORS.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// OpenAPI with JWT Bearer authentication support.
builder.Services.AddOpenApi(options =>
{
    // Register the Bearer security scheme.
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        return Task.CompletedTask;
    });

    // Add the Bearer requirement to protected endpoints only.
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;

        var allowsAnonymous = metadata.OfType<IAllowAnonymous>().Any();
        var requiresAuthorization = metadata.OfType<IAuthorizeData>().Any();

        if (requiresAuthorization && !allowsAnonymous)
        {
            operation.Security ??= [];

            operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        context.Document)] = []
                });
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseRouting();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";

    await next();
});

app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
