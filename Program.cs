
using LearningSystem.Models;
using LearningSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace LearningSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<TeacherLearningSystemContext>(option =>
            option.UseSqlServer(builder.Configuration.GetConnectionString("ConString")));

            //IdentityService
            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<TeacherLearningSystemContext>()
                .AddDefaultTokenProviders();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

            }).
            AddJwtBearer(options =>
            {
                options.SaveToken =true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters=new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey =true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])),
                    ValidateIssuer =true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidateAudience=true,
                    ValidAudience = builder.Configuration["JWT:Audience"]
                };
            });
            builder.Services.AddScoped<AppUserSC>();
            builder.Services.AddScoped<QuestionBankSC>();
            builder.Services.AddScoped<ResultSC>();
            builder.Services.AddScoped<LectureSC>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            app.UseCors("AllowAll");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseStaticFiles(); // ???? ???? ???? ????? ?? wwwroot



            app.MapControllers();
            AppDbInitializer.SeedRoles(app).Wait();
            app.Run();
        }
    }
}
