using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NationalPark1.Data;
using NationalPark1.Models;
using NationalPark1.Repository.IRepository;

namespace NationalPark1.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly Applicationdbncontext _context;
        private readonly AppSettings _appsettings;
        public UserRepository(Applicationdbncontext context,IOptions<AppSettings> appsettings)
        {
            _context = context;
            _appsettings = appsettings.Value;
        }
        public User Authenticate(string username, string Password)
        {
            var Userindb=_context.Users.FirstOrDefault(u=>u.Name == username && u.Password==Password);
            if(Userindb == null)return null;
            //*****jwt
            var tokenHandler = new JwtSecurityTokenHandler();
            var key=Encoding.ASCII.GetBytes(_appsettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name,Userindb.Id.ToString()),
                    new Claim(ClaimTypes.Role,Userindb.Role)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials=new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature)
            };
            var token=tokenHandler.CreateToken(tokenDescriptor);
            Userindb.Token=tokenHandler.WriteToken(token);


            //*****
            Userindb.Password = "";
            return Userindb;
        }

        public bool IsUniqueUser(string username)
        {
            var userindb=_context.Users.FirstOrDefault(u=>u.Name == username);
            if(userindb == null) return true;return false;
        }

        public User Register(string username, string password)
        {
            User user = new User()
            {
                Name = username,
                Password = password,
                Role = "Admin"
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }
    }
}
