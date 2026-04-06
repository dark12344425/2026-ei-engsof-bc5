using GestaoTalentos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoTalentos.Infrastructure
{
    public interface IAreaRepository
    {
        Task<object?> GetByIdAsync(int id);
        Task<List<Area>> GetAllAsync();
        Task<bool> AddAsync(Area area);
        Task<bool> RemoveAsync(int id);
        
    }
}