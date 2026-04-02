using GestaoTalentos.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoTalentos.Infrastructure
{
  
        public class PaisRepository : IPaisRepository
        {
            private readonly AppDbContext _context;
            public PaisRepository(AppDbContext context) => _context = context;

            public async Task<Pais?> GetByIdAsync(int id) => await _context.Pais.FindAsync(id);

            public async Task<List<Pais>> GetAllAsync() => await _context.Pais.AsNoTracking().ToListAsync();

            public async Task AddAsync(Pais pais)
            {
                await _context.Pais.AddAsync(pais);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(Pais pais)
            {
                _context.Pais.Update(pais);
                await _context.SaveChangesAsync();
            }

            public async Task<bool> AnyAsync() => await _context.Pais.AnyAsync();
        }
    }

