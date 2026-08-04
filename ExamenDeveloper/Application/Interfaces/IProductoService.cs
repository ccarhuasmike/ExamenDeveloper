using ExamenDeveloper.Application.DTOs;
using ExamenDeveloper.Domain.Entities;

namespace ExamenDeveloper.Application.Interfaces
{
    public interface IProductoService
    {
        Task<int> CreateAsync(ProductoCreateDto dto);
        Task<bool> UpdateAsync(ProductoUpdateDto dto);
        Task<IEnumerable<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
