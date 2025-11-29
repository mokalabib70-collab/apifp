using LearningSystem.Models;
using LearningSystem.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LearningSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        public AccountController(UserManager<AppUser> userManager, TeacherLearningSystemContext context , IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;

        }
        private readonly UserManager<AppUser> _userManager;
        private readonly TeacherLearningSystemContext _context;
        private readonly IConfiguration _configuration;


        [HttpPost("/register")]
        public async Task<IActionResult> RegisterUser([FromForm] RegisterStudentVM user)
        {
            if (ModelState.IsValid)
            {
                var newUser = new AppUser()
                {

                    FirstName = user.FirstName,
                    MiddleName = user.MiddleName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    Email = user.Email,
                    City = user.City,
                    School = user.School,
                    PhoneNumber = user.PhoneNumber

                };

                IdentityResult result = await _userManager.CreateAsync(newUser, user.Password);
                await _userManager.AddToRoleAsync(newUser, UserRolesVM.Student);
                if (result.Succeeded)
                {
                    var parent = new Parent
                    {
                        ParentFirstName = user.ParentFirstName,
                        ParentLastName = user.ParentLastName,
                        PhoneNumber = user.ParentPhoneNumber,
                        Profession = user.Profession,
                        StudentId = newUser.Id // الربط
                    };
                    _context.Parents.Add(parent);
                    await _context.SaveChangesAsync();

                    return Ok($"user {user.FirstName} {user.MiddleName} {user.LastName} is added");
                }
                else
                {
                    return BadRequest("something bad happened");
                }
            }
            return BadRequest(ModelState);
        }



        [HttpPost("/login")]
        public async Task<IActionResult> login(LoginVM login)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(login.Email);
                if (user != null)
                {
                    if(await _userManager.CheckPasswordAsync(user, login.Password))
                    {
                        var authClaims = new List<Claim>()
                        {
                            new Claim("Name", $"{user.FirstName} {user.MiddleName}"),
                            new Claim("Phone", user.PhoneNumber ?? ""),
                            new Claim(JwtRegisteredClaimNames.Email,user.Email),
                            new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
                        };


                        var userRoles = await _userManager.GetRolesAsync(user);
                        foreach (var role in userRoles)
                        {
                            authClaims.Add(new Claim(ClaimTypes.Role, role));
                        }


                        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));
                        var token = new JwtSecurityToken(
                            issuer: _configuration["JWT:Issuer"],
                            audience: _configuration["JWT:Audience"],
                            claims: authClaims,
                            expires: DateTime.UtcNow.AddMinutes(15),//expiring date
                            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                            );
                        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
                        return Ok(jwtToken);

                    }
                    else
                    {
                        return Unauthorized("the password not correct");
                    }
                }
                else
                {
                    return Unauthorized("this user is not found");
                }
            }

            return BadRequest(ModelState);
        }

    }
}

