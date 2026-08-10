using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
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
