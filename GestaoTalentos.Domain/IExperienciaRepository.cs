using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoTalentos.Domain
{
    public interface IExperienciaRepository
    {
        Task<Experiencia?> GetByIdAsync(int id);
        Task<List<Experiencia>> GetAllAsync();
        Task<bool> AddAsync(Experiencia experiencia); //Aqui nao sei se deveria tbm ter o "Perfil de talento"
        Task UpdateAsync(Experiencia experiencia);
        Task<bool> AnyAsync();
    }
}
