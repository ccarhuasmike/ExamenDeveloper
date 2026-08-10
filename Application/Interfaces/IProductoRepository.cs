using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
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
