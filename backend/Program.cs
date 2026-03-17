using backend.Infrastructure;
using backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["KeycloakSettings:Authority"];
        options.Audience = builder.Configuration["KeycloakSettings:Audience"];
        options.MetadataAddress = builder.Configuration["KeycloakSettings:MetadataAddress"];
        options.RequireHttpsMetadata = builder.Configuration.GetValue<bool>("KeycloakSettings:RequireHttpsMetadata");
        
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["KeycloakSettings:Authority"]
        };
    });

// Register Typed HttpClient with mTLS Handler
builder.Services.AddTransient<MtlsHttpClientHandler>();
builder.Services.AddHttpClient<IKeycloakService, KeycloakMtlsService>()
    .ConfigurePrimaryHttpMessageHandler<MtlsHttpClientHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
