using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record ProductoUpdateDto(int Id, string Nombre, decimal Precio, int Stock);
}

