using Application.DTOs;
using Application.Interfaces;
using Dapper;
using Domain.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public ProductoRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateAsync(ProductoCreateDto dto)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Nombre", dto.Nombre);
            parameters.Add("@Precio", dto.Precio);
            parameters.Add("@Stock", dto.Stock);

            var id = await connection.QuerySingleAsync<int>(
                "sp_Producto_Create",
                parameters,
                commandType: CommandType.StoredProcedure);

            return id;
        }

        public async Task<int> UpdateAsync(ProductoUpdateDto dto)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", dto.Id);
            parameters.Add("@Nombre", dto.Nombre);
            parameters.Add("@Precio", dto.Precio);
            parameters.Add("@Stock", dto.Stock);

            var rowsAffected = await connection.QuerySingleAsync<int>(
                "sp_Producto_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rowsAffected;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            var result = await connection.QueryAsync<Producto>(
                "sp_Producto_GetAll",
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var result = await connection.QueryFirstOrDefaultAsync<Producto>(
                "sp_Producto_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var rowsAffected = await connection.QuerySingleAsync<int>(
                "sp_Producto_Delete",
                parameters,
                commandType: CommandType.StoredProcedure);

            return rowsAffected;
        }
    }
}
