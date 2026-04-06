using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoTalentos.Domain
{
    public interface IRoleRepository
    {
         
        Task<Role?> GetByIdAsync(int id);
        Task<List<Role>> GetAllAsync();
        Task AddAsync(Role role);

        Task DeleteAsync(int id);
    }
}

