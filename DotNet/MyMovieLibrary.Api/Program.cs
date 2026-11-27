using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MyMovieLibrary.Api.Services;
using MyMovieLibrary.Business;
using MyMovieLibrary.Business.Api.Hubs;
using MyMovieLibrary.Business.Entities.Beyond;
using MyMovieLibrary.Business.Entities.Core;
using MyMovieLibrary.Business.Entities.System;
using MyMovieLibrary.Business.Queue;
using MyMovieLibrary.Business.Services;
using MyMovieLibrary.Common;
using MyMovieLibrary.Tmdb;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//----------------------------------------------------------------------------------
// Data Protection Keys
//----------------------------------------------------------------------------------
// Persist data protection keys to disk so tokens/protected payloads survive restarts.
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "Keys");
if (!System.IO.Directory.Exists(keysFolder))
{
    System.IO.Directory.CreateDirectory(keysFolder);
}

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("MyMovieLibrary");

//----------------------------------------------------------------------------------
// Database & Storage Connections
//----------------------------------------------------------------------------------
var coreConnStr = builder.Configuration.GetConnectionString("CoreDb");
var systemConnStr = builder.Configuration.GetConnectionString("System");
var beyondConnStr = builder.Configuration.GetConnectionString("Beyond");
var azureStorageConnStr = builder.Configuration.GetConnectionString("AzureStorage");

builder.Services.AddDbContext<CoreContext>(options => options.UseSqlServer(coreConnStr));
builder.Services.AddDbContext<SystemContext>(options => options.UseSqlServer(systemConnStr));
builder.Services.AddDbContext<BeyondContext>(options => options.UseSqlServer(beyondConnStr));

//----------------------------------------------------------------------------------
// API Provider, Image Downloader & Gemini Translation Service
//----------------------------------------------------------------------------------
var tmdbBearer = builder.Configuration["TMDB:bearer"];
var geminiApiKey = builder.Configuration.GetConnectionString("GoogleGemini");

builder.Services.AddHttpClient<IApiProvider>();
builder.Services.AddScoped<IApiProvider>(sp => new APICore(tmdbBearer!));

builder.Services.AddHttpClient();
builder.Services.AddHttpClient<ImageDownloader>(client =>
{
    client.DefaultRequestHeaders.Add("User-Agent", "MyMovieLibrary-Crawler");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Configure typed client for GeminiTranslationService and inject SignalR hub context.
builder.Services.AddHttpClient<GeminiTranslationService>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(3);
})
.AddTypedClient<GeminiTranslationService>((httpClient, sp) =>
{
    var hubContext = sp.GetRequiredService<IHubContext<TranslationHub, ITranslationClient>>();
    return new GeminiTranslationService(httpClient, geminiApiKey!, hubContext);
});

//----------------------------------------------------------------------------------
// Background Queue & Hosted Worker
//----------------------------------------------------------------------------------
builder.Services.AddSingleton<IQueueManager, QueueManager>();
builder.Services.AddHostedService<QueueWorker>();

//----------------------------------------------------------------------------------
// Azure Blob Storage Container
//----------------------------------------------------------------------------------
builder.Services.AddSingleton(new AzureBlobStorageService(azureStorageConnStr!, "media-library"));

//----------------------------------------------------------------------------------
// Scoped Domain Cores & Services
//----------------------------------------------------------------------------------
builder.Services.AddScoped<BusinessCore>();
builder.Services.AddScoped<BeyondCore>();
builder.Services.AddScoped<SystemCore>();
builder.Services.AddScoped<JwtTokenService>();

//----------------------------------------------------------------------------------
// Authentication & JWT (with SignalR Query String Token Support)
//----------------------------------------------------------------------------------
// TODO: Ensure Jwt:SecretKey is supplied via environment variables or secrets in production.
var jwtSecret = builder.Configuration["Jwt:SecretKey"] ?? "MyMovieLibrary_Super_Secret_Key_2026_@Chia_Colombia";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MyMovieLibraryApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MyMovieLibraryClients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.FromMinutes(5)
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // Browser WebSocket/SignalR clients pass JWT tokens via query string instead of headers.
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
               (path.StartsWithSegments("/hubs/media-queue") || path.StartsWithSegments("/hubs/translation")))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

//----------------------------------------------------------------------------------
// Controllers & Swagger / OpenAPI
//----------------------------------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MyMovieLibrary API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT authentication using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
            Array.Empty<string>()
        }
    });
});

//----------------------------------------------------------------------------------
// File Logger
//----------------------------------------------------------------------------------
var logsFolder = Path.Combine(builder.Environment.ContentRootPath, "logs");
if (!System.IO.Directory.Exists(logsFolder))
{
    System.IO.Directory.CreateDirectory(logsFolder);
}

var logFilePath = Path.Combine(logsFolder, $"mymovielibrary-{DateTime.Now:yyyyMMdd}.log");

builder.Logging.ClearProviders();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddProvider(new FileLoggerProvider(logFilePath));

//----------------------------------------------------------------------------------
// CORS Policies (Development vs Production)
//----------------------------------------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.SetIsOriginAllowed(origin => new Uri(origin).IsLoopback)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });

    options.AddPolicy("ProductionCorsPolicy", policy =>
    {
        policy.WithOrigins(
            "https://mymovielibrary-web.web.app",
            "http://localhost:8101",
            "http://localhost:8100",
            "http://localhost:5000"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

//----------------------------------------------------------------------------------
// SignalR Hubs
//----------------------------------------------------------------------------------
builder.Services.AddSignalR();

//----------------------------------------------------------------------------------
// HTTP Request Pipeline
//----------------------------------------------------------------------------------
var app = builder.Build();

if (!builder.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseCors("ProductionCorsPolicy");
}
else
{
    app.UseCors("CorsPolicy");
}

app.UseSwagger();
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
}
else
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyMovieLibrary API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<MediaQueueHub>("/hubs/media-queue");
app.MapHub<TranslationHub>("/hubs/translation");
app.MapControllers();

app.Run();