using ExamenDeveloper.Application.DTOs;
using ExamenDeveloper.Application.Interfaces;
using ExamenDeveloper.Domain.Entities;
using ExamenDeveloper.Infrastructure.Repositories;

namespace ExamenDeveloper.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(ProductoCreateDto dto)
        {
            return await _repository.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(ProductoUpdateDto dto)
        {
            var rowsAffected = await _repository.UpdateAsync(dto);
            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var rowsAffected = await _repository.DeleteAsync(id);
            return rowsAffected > 0;
        }
    }
}
