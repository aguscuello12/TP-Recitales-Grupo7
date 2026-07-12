using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP.Recitales.Api.Data;
using TP.Recitales.Api.DTOs;
using TP.Recitales.Api.Models;
using TP.Recitales.Api.Services;

namespace TP.Recitales.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TokenService _tokenService;

        public UsersController(ApplicationDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register(RegisterUserDto dto)
        {
            // Verificar que no exista ya un usuario con ese UserName
            var existe = await _context.Users.AnyAsync(u => u.UserName == dto.UserName);
            if (existe)
            {
                return BadRequest("Ya existe un usuario con ese nombre de usuario.");
            }

            // Generar salt y hash
            var salt = PasswordHasher.GenerateSalt();
            var hash = PasswordHasher.HashPassword(dto.Password, salt);

            // Crear el usuario
            var user = new User
            {
                UserName = dto.UserName,
                Salt = salt,
                PasswordHash = hash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                Id = user.Id,
                UserName = user.UserName
            };

            return Ok(response);
        }
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            // Buscar el usuario
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if (user == null)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            // Verificar la contraseña
            var passwordValida = PasswordHasher.VerifyPassword(dto.Password, user.Salt, user.PasswordHash);
            if (!passwordValida)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            // Buscar los privilegios del usuario
            var privilegios = await _context.UsersPrivileges
                .Where(up => up.UserId == user.Id)
                .Include(up => up.Privilege)
                .Select(up => up.Privilege.Description)
                .ToListAsync();

            // Generar tokens
            var accessToken = _tokenService.GenerateAccessToken(user, privilegios);
            var refreshTokenValue = _tokenService.GenerateRefreshToken();

            // Guardar el refresh token en la base
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue
            });
        }
        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenDto dto)
        {
            // Buscar el refresh token en la base
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken);

            if (storedToken == null)
            {
                return Unauthorized("Refresh token inválido.");
            }

            // Verificar que no haya vencido
            if (storedToken.Expires < DateTime.UtcNow)
            {
                return Unauthorized("Refresh token vencido, iniciá sesión de nuevo.");
            }

            var user = storedToken.User;

            // Buscar privilegios actualizados del usuario
            var privilegios = await _context.UsersPrivileges
                .Where(up => up.UserId == user.Id)
                .Include(up => up.Privilege)
                .Select(up => up.Privilege.Description)
                .ToListAsync();

            // Generar un nuevo access token
            var newAccessToken = _tokenService.GenerateAccessToken(user, privilegios);

            // Generar un nuevo refresh token y "rotarlo" (invalidar el anterior)
            var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

            _context.RefreshTokens.Remove(storedToken);
            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenValue,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenValue
            });
        }
        // GET: api/users
        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "VerUsuarios")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAll()
        {
            var users = await _context.Users
                .Select(u => new UserResponseDto { Id = u.Id, UserName = u.UserName })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "VerUsuarios")]
        public async Task<ActionResult<UserResponseDto>> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(new UserResponseDto { Id = user.Id, UserName = user.UserName });
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "EditarUsuarios")]
        public async Task<IActionResult> Update(int id, RegisterUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Si cambia el UserName, verificar que no choque con otro usuario existente
            if (user.UserName != dto.UserName)
            {
                var existe = await _context.Users.AnyAsync(u => u.UserName == dto.UserName && u.Id != id);
                if (existe)
                {
                    return BadRequest("Ya existe otro usuario con ese nombre de usuario.");
                }
                user.UserName = dto.UserName;
            }

            // Si mandó una password nueva, la re-hasheamos
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var salt = PasswordHasher.GenerateSalt();
                user.Salt = salt;
                user.PasswordHash = PasswordHasher.HashPassword(dto.Password, salt);
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "BorrarUsuarios")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/users/5/privileges
        [HttpPost("{id}/privileges")]
        [Microsoft.AspNetCore.Authorization.Authorize(Policy = "EditarUsuarios")]
        public async Task<IActionResult> AssignPrivileges(int id, AssignPrivilegesDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Borramos los privilegios actuales del usuario
            var actuales = _context.UsersPrivileges.Where(up => up.UserId == id);
            _context.UsersPrivileges.RemoveRange(actuales);

            // Asignamos los nuevos
            foreach (var privilegeId in dto.PrivilegeIds)
            {
                _context.UsersPrivileges.Add(new UserPrivilege
                {
                    UserId = id,
                    PrivilegeId = privilegeId
                });
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}