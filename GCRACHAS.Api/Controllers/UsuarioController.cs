using GCRACHAS.BO;
using GCRACHAS.BO.Interfaces;
using GCRACHAS.Model;
using GCRACHAS.Model.DTOs;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace GCRACHAS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioBO _usuarioBO;
        public UsuarioController(IUsuarioBO usuarioNegocio) { _usuarioBO = usuarioNegocio; }

        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> GetAll()
        {
            var usuarios = await _usuarioBO.GetAllAsync();
            return Ok(usuarios);
           
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetById(Guid id)
        {
            var usuario = await _usuarioBO.GetByIdAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> Create([FromBody] Usuario usuario)
        {
            var novoUsuario = await _usuarioBO.CreateAsync(usuario);
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Usuario>> Update(Guid id, [FromBody] Usuario usuario)
        {
            var usuarioAtualizado = await _usuarioBO.UpdateAsync(usuario);
            return Ok(usuarioAtualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {//
            var usuario = await _usuarioBO.GetByIdAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });

            if (string.Equals(usuario.Login?.Trim(), "admin", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "O usuário 'admin' é protegido e não pode ser excluído." });

            var sucesso = await _usuarioBO.DeleteAsync(id);
                return NotFound(new { message = "Usuário não encontrado" });
            return NoContent();
        }

        // POST /api/Usuarios/autenticar
        [HttpPost("autenticar")]
        public async Task<ActionResult<Usuario>> Autenticar([FromBody] Login loginRequest)
        {
            if (string.IsNullOrWhiteSpace(loginRequest.Nome) || string.IsNullOrWhiteSpace(loginRequest.Senha))
                return BadRequest(new { message = "Nome e senha são obrigatórios." });

            var usuario = await _usuarioBO.AutenticarAsync(loginRequest.Nome, loginRequest.Senha);
            if (usuario == null)
                return Unauthorized(new { message = "Nome ou senha inválidos." });

            return Ok(usuario);
        }
    }
}
