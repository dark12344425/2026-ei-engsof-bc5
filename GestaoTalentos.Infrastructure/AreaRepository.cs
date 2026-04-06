using GestaoTalentos.Domain;
using GestaoTalentos.Infrastructure.Migrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Area = GestaoTalentos.Domain.Area;

namespace GestaoTalentos.Infrastructure;

public class AreaRepository : IAreaRepository
{
    private readonly AppDbContext _context;
    public AreaRepository(AppDbContext context) => _context = context;

    public async Task<Object> GetByIdAsync(int id)
    {
        return await _context.Areas.FindAsync(id);
    }

    // Listar todas as areas
    public async Task<List<Area>> GetAllAsync() =>
        await _context.Areas.AsNoTracking().ToListAsync();



    // Adicionar uma nova area
    public async Task<bool> AddAsync(Area area)
    {
        var existe = await _context.Areas.AnyAsync(a => a.name == area.name);
        if (existe)
            return false;

        await _context.Areas.AddAsync(area);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var area = await _context.Areas.FindAsync(id);
        if (area == null)
            return false;

        _context.Areas.Remove(area);
        await _context.SaveChangesAsync();
        return true;
    }

}
