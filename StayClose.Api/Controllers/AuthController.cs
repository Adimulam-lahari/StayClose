using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StayClose.Api.Data;
using StayClose.Api.DTOs;
using StayClose.Api.Entities;
using Microsoft.AspNetCore.Authorization;
namespace StayClose.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var existingUser = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }
            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                //PasswordHash = dto.Password // we will hash later
                 DisplayName = dto.DisplayName
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("User registered successfully");
        }







        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            if (user == null)
            {
                return BadRequest("User not found");
            }

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return BadRequest("Invalid password");
            }

            // Create JWT Token
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(jwtToken);
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                UserId = userId,
                Email = email
            });
        }

        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = _context.Users.FirstOrDefault(x => x.Id.ToString() == userId);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(new
            {
                user.Id,
                user.Email,
                user.DisplayName
            });
        }


        [HttpPut("profile")]
        [Authorize]
        public IActionResult UpdateProfile(UpdateProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = _context.Users.FirstOrDefault(x => x.Id.ToString() == userId);

            if (user == null)
            {
                return NotFound("User not found");
            }

            user.DisplayName = dto.DisplayName;

            _context.SaveChanges();

            return Ok("Profile updated successfully");
        }


        [HttpPost("send-request")]
        [Authorize]
        public IActionResult SendFriendRequest(int receiverUserId)
        {
            var senderUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            if (senderUserId == receiverUserId)
            {
                return BadRequest("You cannot send request to yourself");
            }

            var existingRequest = _context.FriendRequests.FirstOrDefault(x =>
                x.SenderUserId == senderUserId &&
                x.ReceiverUserId == receiverUserId &&
                x.Status == "Pending");

            if (existingRequest != null)
            {
                return BadRequest("Request already sent");
            }

            var request = new FriendRequest
            {
                SenderUserId = senderUserId,
                ReceiverUserId = receiverUserId
            };

            _context.FriendRequests.Add(request);
            _context.SaveChanges();

            return Ok("Friend request sent");
        }

        [HttpPost("accept-request")]
        [Authorize]
        public IActionResult AcceptFriendRequest(int requestId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var request = _context.FriendRequests.FirstOrDefault(x => x.Id == requestId);

            if (request == null)
            {
                return NotFound("Request not found");
            }

            if (request.ReceiverUserId != userId)
            {
                return BadRequest("You are not authorized to accept this request");
            }

            if (request.Status != "Pending")
            {
                return BadRequest("Request already handled");
            }

            request.Status = "Accepted";

            _context.SaveChanges();

            return Ok("Friend request accepted");
        }


        [HttpPost("reject-request")]
        [Authorize]
        public IActionResult RejectFriendRequest(int requestId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var request = _context.FriendRequests.FirstOrDefault(x => x.Id == requestId);

            if (request == null)
            {
                return NotFound("Request not found");
            }

            if (request.ReceiverUserId != userId)
            {
                return BadRequest("You are not authorized to reject this request");
            }

            if (request.Status != "Pending")
            {
                return BadRequest("Request already handled");
            }

            request.Status = "Rejected";

            _context.SaveChanges();

            return Ok("Friend request rejected");
        }


        [HttpGet("friend-requests")]
        [Authorize]
        public IActionResult GetFriendRequests()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var requests = _context.FriendRequests
                .Where(x => x.ReceiverUserId == userId && x.Status == "Pending")
                .Join(_context.Users,
                    request => request.SenderUserId,
                    user => user.Id,
                    (request, user) => new
                    {
                        request.Id,
                        SenderId = user.Id,
                        SenderName = user.DisplayName,
                        SenderEmail = user.Email,
                        request.CreatedAt
                    })
                .ToList();

            return Ok(requests);
        }
        [HttpGet("friends")]
        [Authorize]
        public IActionResult GetFriends()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var friends = _context.FriendRequests
                .Where(x =>
                    (x.SenderUserId == userId || x.ReceiverUserId == userId) &&
                    x.Status == "Accepted")
                .Select(x => new
                {
                    FriendId = x.SenderUserId == userId ? x.ReceiverUserId : x.SenderUserId
                })
                .Join(_context.Users,
                    friend => friend.FriendId,
                    user => user.Id,
                    (friend, user) => new
                    {
                        user.Id,
                        user.DisplayName,
                        user.Email
                    })
                .ToList();

            return Ok(friends);
        }

        [HttpPost("pulse")]
        [Authorize]
        public IActionResult CreatePulse(DailyPulse dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var pulse = new DailyPulse
            {
                UserId = userId,
                Weather = dto.Weather,
                Energy = dto.Energy,
                Note = dto.Note
            };

            _context.DailyPulses.Add(pulse);
            _context.SaveChanges();

            return Ok("Pulse created");
        }


        [HttpGet("friends-pulses")]
        [Authorize]
        public IActionResult GetFriendsPulses()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var friendIds = _context.FriendRequests
                .Where(x =>
                    (x.SenderUserId == userId || x.ReceiverUserId == userId) &&
                    x.Status == "Accepted")
                .Select(x => x.SenderUserId == userId ? x.ReceiverUserId : x.SenderUserId)
                .ToList();

            var pulses = _context.DailyPulses
                .Where(p => friendIds.Contains(p.UserId))
                .Join(_context.Users,
                    pulse => pulse.UserId,
                    user => user.Id,
                    (pulse, user) => new
                    {
                        user.DisplayName,
                        pulse.Weather,
                        pulse.Energy,
                        pulse.Note,
                        pulse.CreatedAt
                    })
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return Ok(pulses);
        }
        [HttpGet("my-pulses")]
        [Authorize]
        public IActionResult GetMyPulses()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var pulses = _context.DailyPulses
                .Where(p => p.UserId == userId)
                .Join(_context.Users,
                    p => p.UserId,
                    u => u.Id,
                    (p, u) => new
                    {
                        Type = "Pulse",
                        User = u.DisplayName,
                        Weather = p.Weather,
                        Energy = p.Energy,
                        Note = p.Note,

                        //Content = p.Note,
                        Time = p.CreatedAt
                    })
                .OrderByDescending(x => x.Time)
                .ToList();

            return Ok(pulses);
        }


        [HttpPost("capsule")]
        [Authorize]
        public IActionResult CreateCapsule(string content, string intent, List<int> recipientIds)
        {
            var senderUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var capsule = new Capsule
            {
                SenderUserId = senderUserId,
                Content = content,
                Intent = intent
            };

            _context.Capsules.Add(capsule);
            _context.SaveChanges();

            foreach (var recipientId in recipientIds)
            {
                var recipient = new CapsuleRecipient
                {
                    CapsuleId = capsule.Id,
                    RecipientUserId = recipientId
                };

                _context.CapsuleRecipients.Add(recipient);
            }

            _context.SaveChanges();

            return Ok("Capsule sent");
        }
        [HttpGet("capsules")]
        [Authorize]
        public IActionResult GetCapsules()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var capsules = _context.CapsuleRecipients
                .Where(cr => cr.RecipientUserId == userId)
                .Join(_context.Capsules,
                    cr => cr.CapsuleId,
                    c => c.Id,
                    (cr, c) => c)
                .Join(_context.Users,
                    c => c.SenderUserId,
                    u => u.Id,
                    (c, u) => new
                    {
                        c.Id,
                        c.Content,
                        c.Intent,
                        SenderName = u.DisplayName,
                        SenderEmail = u.Email,
                        c.CreatedAt
                    })
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return Ok(capsules);
        }
        [HttpGet("my-capsules")]
        [Authorize]
        public IActionResult GetMyCapsules()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var capsules = _context.Capsules
                .Where(c => c.SenderUserId == userId)
                .Select(c => new
                {
                    c.Id,
                    c.Content,
                    c.Intent,
                    c.CreatedAt
                })
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return Ok(capsules);
        }

        [HttpGet("dashboard")]
        [Authorize]
        public IActionResult GetDashboard()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            // Friend IDs
            var friendIds = _context.FriendRequests
                .Where(x =>
                    (x.SenderUserId == userId || x.ReceiverUserId == userId) &&
                    x.Status == "Accepted")
                .Select(x => x.SenderUserId == userId ? x.ReceiverUserId : x.SenderUserId)
                .ToList();

            // Pulses
            var pulses = _context.DailyPulses
                .Where(p => friendIds.Contains(p.UserId))
                .Join(_context.Users,
                    p => p.UserId,
                    u => u.Id,
                    (p, u) => new
                    {
                        Type = "Pulse",
                        User = u.DisplayName,
                        Content = p.Note,
                        Time = p.CreatedAt
                    });

            // Capsules
            var capsules = _context.CapsuleRecipients
                .Where(cr => cr.RecipientUserId == userId)
                .Join(_context.Capsules,
                    cr => cr.CapsuleId,
                    c => c.Id,
                    (cr, c) => c)
                .Join(_context.Users,
                    c => c.SenderUserId,
                    u => u.Id,
                    (c, u) => new
                    {
                        Type = "Capsule",
                        User = u.DisplayName,
                        Content = c.Content,
                        Time = c.CreatedAt
                    });

            var dashboard = pulses
                .Concat(capsules)
                .OrderByDescending(x => x.Time)
                .ToList();

            return Ok(dashboard);
        }














    }
}