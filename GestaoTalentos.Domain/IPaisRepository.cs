using GestaoTalentos.Domain;

namespace GestaoTalentos.Infrastructure
{
    public interface IPaisRepository
    {
        Task<Pais?> GetByIdAsync(int id);
        Task<List<Pais>> GetAllAsync();
        Task<bool> AddAsync(Pais pais);
        Task UpdateAsync(Pais pais);
        Task<bool> AnyAsync();
    }
}