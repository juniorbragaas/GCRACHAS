using GCRACHAS.Data.Context;
using GCRACHAS.Model;
using GCRACHAS.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GCRACHAS.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> AutenticarAsync(string usuario, string senha)
        {
            return await _context.Usuario.Where(u => u.Login == usuario && u.Senha == senha).FirstOrDefaultAsync();
        }

        public async Task<Usuario> CreateAsync(Usuario entity)
        {
            _context.Usuario.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public  async  Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.Usuario.FindAsync(id);
            if (entity == null) return false;

            _context.Usuario.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async  Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuario.ToListAsync();
        }

        public async Task<Usuario> GetByIdAsync(Guid id)
        {
            return await _context.Usuario.FindAsync(id);
        }

        public async Task<Usuario> UpdateAsync(Usuario entity)
        {
            _context.Usuario.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
       
    }
}
