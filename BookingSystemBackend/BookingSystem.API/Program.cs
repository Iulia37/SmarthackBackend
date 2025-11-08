using BookingSystem.DataAccess;
using BookingSystem.DataAccess.Repositories;
using BookingSystem.Domain.Interfaces;
using BookingSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Nelibur.ObjectMapper;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using BookingSystem.Domain.Interfaces;
using BookingSystem.DataAccess.Repositories;
using BookingSystem.DTO.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// configurare DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["AppSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["AppSettings:Audience"],
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:Token"]!)),
            ValidateIssuerSigningKey = true
        };
    });

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

TinyMapper.Bind<User, UserDTO>();
TinyMapper.Bind<UserDTO, User>();

TinyMapper.Bind<User, LoginUserDTO>();
TinyMapper.Bind<LoginUserDTO, User>();

TinyMapper.Bind<User, RegisterUserDTO>();
TinyMapper.Bind<RegisterUserDTO, User>();

TinyMapper.Bind<Role, RoleDTO>();
TinyMapper.Bind<RoleDTO, Role>();


builder.Configuration.AddEnvironmentVariables();


//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowApi",
//        policy => policy.WithOrigins("https://localhost:7036")
//                        .AllowAnyHeader()
//                        .AllowAnyMethod());
//});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVercel", policy =>
        policy.WithOrigins("https://your-vercel-domain.vercel.app")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();
app.Urls.Add("http://0.0.0.0:8080");

app.UseCors("AllowVercel");

//app.UseCors("AllowApi");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
