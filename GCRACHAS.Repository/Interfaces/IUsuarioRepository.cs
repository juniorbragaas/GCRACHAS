using GCRACHAS.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace GCRACHAS.Repository.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario> GetByIdAsync(Guid id);
        Task<Usuario> CreateAsync(Usuario entity);
        Task<Usuario> UpdateAsync(Usuario entity);
        Task<bool> DeleteAsync(Guid id);
        Task<Usuario> AutenticarAsync(string usuario, string senha);
    }
}
