using GestaoTalentos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestaoTalentos.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GestaoTalentos.Infrastructure
{
    public class ExperienciaRepository : IExperienciaRepository
    {
        private readonly AppDbContext _context;

        public ExperienciaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Experiencia?> GetByIdAsync(int id)
        {
            return await _context.Experiencias.FindAsync(id);
        }

        public async Task<List<Experiencia>> GetAllAsync()
        {
            return await _context.Experiencias.ToListAsync();
        }

        public async Task<bool> AddAsync(Experiencia experiencia)
        {
            // Evitar duplicados se quiser
            if (experiencia == null)
                return false;

            await _context.Experiencias.AddAsync(experiencia);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateAsync(Experiencia experiencia)
        {
            _context.Experiencias.Update(experiencia);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.Experiencias.AnyAsync();
        }
    }
}
