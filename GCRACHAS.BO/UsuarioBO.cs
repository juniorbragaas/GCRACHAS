using GCRACHAS.BO.Interfaces;
using GCRACHAS.Model;
using GCRACHAS.Repository.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace GCRACHAS.BO;

public class UsuarioBO : IUsuarioBO
{
    private readonly IUsuarioRepository _usuariosRepository;

    public UsuarioBO(IUsuarioRepository usuariosRepository)
    {
        _usuariosRepository = usuariosRepository;
    }

    public async Task<Usuario> AutenticarAsync(string usuario,string senha)
    {
        string senhaMd5 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(senha))).ToLowerInvariant();
        return await _usuariosRepository.AutenticarAsync(usuario, senhaMd5);
    }

    public async Task<Usuario> CreateAsync(Usuario entity)
    {
        entity.Senha = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(entity.Senha))).ToLowerInvariant();
        return await _usuariosRepository.CreateAsync(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _usuariosRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        return await _usuariosRepository.GetAllAsync();
    }

    public async Task<Usuario> GetByIdAsync(Guid id)
    {
        return await _usuariosRepository.GetByIdAsync(id);
    }

    public async Task<Usuario> UpdateAsync(Usuario entity)
    {
        entity.Senha = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(entity.Senha))).ToLowerInvariant();
        return await _usuariosRepository.UpdateAsync(entity);
    }
}
