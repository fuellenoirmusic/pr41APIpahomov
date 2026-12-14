using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();


var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
    "StaffAccess-Training-Secret-Key-2026-Only"));
builder.Services.AddSingleton(key);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();
var app = builder.Build();
// TODO: подключение Authentication и Authorization до MapControllers().
app.UseAuthentication(); // Проверка токена
app.UseAuthorization();  // Проверка требований доступа
app.MapControllers();
app.Run("http://localhost:5000");





