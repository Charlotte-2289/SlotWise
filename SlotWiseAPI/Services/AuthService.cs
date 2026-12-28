using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SlotWiseAPI.Data;
using SlotWiseAPI.Dtos;
using SlotWiseAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SlotWiseAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationContext _context;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<UserItem> _passwordHasher;

        //Inject through constructor
        public AuthService(ApplicationContext context, IConfiguration config, PasswordHasher<UserItem> passwordHasher)
        {
            _context = context;
            _config = config;
            _passwordHasher = passwordHasher;
        }
        //Retrieves the user's profile
        public async Task<UserResponse>? GetUserProfileAsync(Guid userID)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=>u.UserID==userID);
            if (user == null)
            {
                return null;
            }
            return MapUserResponse(user);
        }

        //Login to account
        public async Task<LoginResponseDto> LoginAsync(LoginUserRequest dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            var user = await _context.Users.FirstOrDefaultAsync(u=>u.Email==email);

            if (user == null) { 
                throw new UnauthorizedAccessException("Invalid email or password");
            }
            //Verify the submitted password against the stored hash
            var verificationResult = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, dto.Password);

            if (verificationResult== PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }
            //generate a new token  after successful login
            string token = GenerateJwtToken(user);
            return new LoginResponseDto { Token =token, User=MapUserResponse(user)};

        }


        //Register a new user
        public async Task<LoginResponseDto> RegisterAsync(RegisterUserRequest dto)
        {
            //first check whether the email exists
            bool emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);

            if (emailExists)
            {
                throw new InvalidOperationException("An account with this email already exists.");
            }
            //Create a new user
            var user = new UserItem
            {
                UserID = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email.Trim().ToLowerInvariant()
            };
            //hash the password
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            //Generete a jwt token for this user after successful login
            var token = GenerateJwtToken(user); 

            return new LoginResponseDto { Token=token,User=MapUserResponse(user)};
        }

        //Generate a jwt token
        private string GenerateJwtToken(UserItem user)
        {
            string? key = _config["Jwt:Key"];
            string? issuer = _config["Jwt:Issuer"];
            string? audience = _config["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(key)
                || string.IsNullOrWhiteSpace(issuer)
                || string.IsNullOrWhiteSpace(audience)) {
                throw new InvalidOperationException("Jwt configuration is missing");

            }
            //security key
            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            //signing credentials
            var credentials = new SigningCredentials(
                securitykey,
                SecurityAlgorithms.HmacSha256

                );
            //store user id and email in the token
            var claims = new[] { 
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Email,user.Email)};

            var token = new JwtSecurityToken(issuer: issuer,
                                             audience: audience,
                                             claims: claims,
                                             expires: DateTime.Now.AddMinutes(Convert.ToDouble(
                                                 _config["Jwt:ExpiryMinutes"] ?? "60")),
                                             signingCredentials: credentials);
           return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //Convert the user item into UserResponseDto
        private static UserResponse MapUserResponse(UserItem user)
        {
            return new UserResponse { 
             UserId= user.UserID,
             FirstName= user.FirstName,
             LastName= user.LastName,
             Email= user.Email
            };

        }
    }
}
