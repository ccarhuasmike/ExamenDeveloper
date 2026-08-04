using ExamenDeveloper.Application.DTOs;
using ExamenDeveloper.Domain.Entities;

namespace ExamenDeveloper.Infrastructure.Repositories
{
    public interface IProductoRepository
    {
        Task<int> CreateAsync(ProductoCreateDto dto);
        Task<int> UpdateAsync(ProductoUpdateDto dto);
        Task<IEnumerable<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<int> DeleteAsync(int id);
    }
}
