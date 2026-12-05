using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ShipApi.Application;
using ShipApi.Auth;
using ShipApi.Endpoints;
using ShipApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

string Required(string name) => builder.Configuration[name] is { Length: > 0 } v
    ? v : throw new InvalidOperationException($"Thiếu cấu hình {name}");

var jwtKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Required("Jwt:Key")));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(Required("ConnectionStrings:Default"),
    builder.Configuration["Zalo:SecretKey"] ?? "");
builder.Services.AddSingleton(new JwtTokenService(jwtKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = "ShipApi",
        ValidAudience = "shipapp",
        IssuerSigningKey = jwtKey
    };
});
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:3000", "http://localhost:2999").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthEndpoints();
app.MapAuthEndpoints(app.Environment.IsDevelopment());
app.MapTripEndpoints();

app.Run();