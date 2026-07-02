using GCRACHAS.BO;
using GCRACHAS.BO.Interfaces;
using GCRACHAS.Model;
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
            //var usuarios = await _usuarioBO.ListarAsync();
            //return Ok(usuarios);
            return NotFound(new { message = "Usuário não encontrado" });
            //return Ok(usuario);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetById(Guid id)
        {
            //var usuario = await _usuarioBO.ObterPorIdAsync(id);
            //if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });
            //return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> Create([FromBody] Usuario usuario)
        {
            //var novoUsuario = await _usuarioBO.CriarAsync(usuario);
            //return CreatedAtAction(nameof(GetById), new { id = novoUsuario.Id }, novoUsuario);
            return NotFound(new { message = "Usuário não encontrado" });
            //return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Usuario>> Update(Guid id, [FromBody] Usuario usuario)
        {
            //var usuarioAtualizado = await _usuarioBO.AtualizarAsync(id, usuario);
            //return Ok(usuarioAtualizado);
            return NotFound(new { message = "Usuário não encontrado" });
            //return Ok(usuario);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {//
            //var usuario = await _usuarioBO.ObterPorIdAsync(id);
            //if (usuario == null)
              //  return NotFound(new { message = "Usuário não encontrado" });

           // if (string.Equals(usuario.Nome?.Trim(), "admin", StringComparison.OrdinalIgnoreCase))
              //  return BadRequest(new { message = "O usuário 'admin' é protegido e não pode ser excluído." });

            //var sucesso = await _usuarioBO.RemoverAsync(id);
           // if (!sucesso)
                //return NotFound(new { message = "Usuário não encontrado" });
            return NoContent();
        }

        // POST /api/Usuarios/autenticar
        [HttpPost("autenticar")]
        public async Task<ActionResult<Usuario>> Autenticar([FromBody] LoginRequest login)
        {
           // if (string.IsNullOrWhiteSpace(login.Nome) || string.IsNullOrWhiteSpace(login.Senha))
             //   return BadRequest(new { message = "Nome e senha são obrigatórios." });

            //var usuario = await _usuarioBO.AutenticarAsync(login.Nome, login.Senha);
           // if (usuario == null)
                return Unauthorized(new { message = "Nome ou senha inválidos." });

          //  return Ok(usuario);
        }
    }
}
