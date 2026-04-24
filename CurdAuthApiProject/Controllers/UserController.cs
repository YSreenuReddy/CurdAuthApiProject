using CurdAuthApiProject.Data;
using CurdAuthApiProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace CurdAuthApiProject.Controllers
{
    [ApiController] // ✅ IMPORTANT
    [Route("api/[controller]")] 
    public class UserController : ControllerBase
    {
        private readonly AppDbContext db;

        // dependency Injection
        public UserController(AppDbContext context)
        {
            db = context;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginVM login)
        {
            var user = db.tblUsers
                .FirstOrDefault(x => x.Email == login.Email && x.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var claims = new[]
            {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("Kf8s9DkL3n2Pq7XyZ0mW8aBcDeFgHiJkLmNoPqRsTuV=")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                user = user
            });
        }

        // GET ALL (Protected)
        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            return Ok(db.tblUsers.ToList());
        }

        //  GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = db.tblUsers.Find(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // REGISTER
        [HttpPost]
        public IActionResult Create(User user)
        {
            db.tblUsers.Add(user);
            db.SaveChanges();
            return Ok(user);
        }

        // ✏ UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, User user)
        {
            var existingUser = db.tblUsers.Find(id);
            if (existingUser == null) return NotFound();

            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;

            db.SaveChanges();
            return Ok(existingUser);
        }

        // ❌ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = db.tblUsers.FirstOrDefault(x => x.Id == id);

            if (user == null)
            {
                // ✅ do NOT send 404 → avoids frontend error
                return Ok(new { message = "User already deleted" });
            }

            db.tblUsers.Remove(user);
            db.SaveChanges();

            return Ok(new { message = "Deleted Successfully" });
        }
    }
}

