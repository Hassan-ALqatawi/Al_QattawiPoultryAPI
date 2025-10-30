using Al_QattawiPoultryAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Shared.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<UserMaing> _userManager;
        private readonly IConfiguration _configuration;
        public AccountController(UserManager<UserMaing> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }


        [HttpPost]
        public async Task<ActionResult> Register(AdminLoginDTO register)
        {
            if (ModelState.IsValid)
            {
                var newUser = new UserMaing { UserName = register.UserName };


                var result = await _userManager.CreateAsync(newUser, register.Password); // Create a new user with the provided model and password
                if (result.Succeeded)
                {
                    return Ok(result);
                    //return Ok("Success");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("hassan", error.Description);
                    }
                }
            }

            return BadRequest(ModelState);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(AdminLoginDTO model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.UserName); // Find a user by user name
                if (user != null && await _userManager.CheckPasswordAsync(user, model.Password)) // Check if the user exists and the password is correct
                {

                    var token = await TokenOptions(user); // Generate a token for the user

                    return Ok(token); // Return the token
                }


                ModelState.AddModelError("", "Invalid UserName or Password");
            }
            return BadRequest(ModelState);
        }


        private async Task<object> TokenOptions(UserMaing user)
        {
            var clamis = new List<Claim>(); // Create a list of claims
            //clamis.Add(new Claim("name","value"));
            clamis.Add(new Claim(ClaimTypes.Name, user.UserName)); // Add a claim with the user's name
            clamis.Add(new Claim(ClaimTypes.NameIdentifier, user.Id)); // Add a claim with the user's ID
            clamis.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())); // Add a claim with a unique identifier
            var roles = await _userManager.GetRolesAsync(user); // Get the roles of the user
            foreach (var role in roles)
            {
                clamis.Add(new Claim(ClaimTypes.Role, role)); // Add a claim with the user's role
                Console.WriteLine("role", role);
            }

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"])); // Get the secret key from appsettings.json
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Create a new signing credential
            var token = new JwtSecurityToken(

                claims: clamis,
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.MaxValue,
                signingCredentials: creds

            ); // Create a new JWT token

            var _token = new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            }; // Create a new object with the token and expiration date

            return _token;
        }


    }
}
