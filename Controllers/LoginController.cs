using Microsoft.AspNetCore.Mvc;
using Frellas1.Services;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLogin([FromBody] CreateLoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            // Usar service para validações
            if (!await _loginService.ValidateLoginDataAsync(request))
            {
                return BadRequest("Invalid login data. Usuario and senha must be at least 3 and 6 characters respectively.");
            }

            try
            {
                var createdLogin = await _loginService.CreateLoginAsync(request);
                return CreatedAtAction(nameof(GetLoginById), new { id = createdLogin.id_login }, createdLogin);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoginById(int id)
        {
            var login = await _loginService.GetLoginByIdAsync(id);

            if (login == null)
            {
                return NotFound();
            }

            return Ok(login);
        }


        [HttpPost]
        [Route("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticateRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Usuario) || string.IsNullOrEmpty(request.Senha))
            {
                Console.WriteLine("Invalid login request.(NULL)");
                return BadRequest("Invalid login request.");
            }

            var user = await _loginService.AuthenticateAsync(request.Usuario, request.Senha);

            if (user == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(new { user, tipo_usuario = user.tipo_usuario });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLogin(int id)
        {
            var success = await _loginService.DeleteLoginAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateLogin(int id, [FromBody] CreateLoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            // Usar service para validações
            if (!await _loginService.ValidateLoginDataAsync(request))
            {
                return BadRequest("Invalid login data. Usuario and senha must be at least 3 and 6 characters respectively.");
            }

            try
            {
                var updatedLogin = await _loginService.UpdateLoginAsync(id, request);
                if (updatedLogin == null)
                {
                    return NotFound();
                }
                return Ok(updatedLogin);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}