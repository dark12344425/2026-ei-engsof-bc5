using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GestaoTalentos.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestaoTalentos.Infrastructure;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;
    private DbSet<Role> Roles => _context.Set<Role>();

    public RoleRepository(AppDbContext context) => _context = context;

    public async Task<Role?> GetByIdAsync(int id)
        => await Roles.FindAsync(id);

    
    public async Task<List<Role>> GetAllAsync()
        => await Roles.AsNoTracking().ToListAsync();

    
    public async Task AddAsync(Role role)
    {
        await Roles.AddAsync(role);
        await _context.SaveChangesAsync();
    }

 
    

    
    public async Task DeleteAsync(int id)
    {
        var entity = await Roles.FindAsync(id);
        if (entity != null)
        {
            Roles.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    
   
}