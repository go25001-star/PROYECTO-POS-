using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_entidades
{
    public class Producto
    {
        public int id { get; set; } //PK autoincremental
        public string nombre { get; set; } // Nombre del producto
        public decimal precio { get; set; } // Precio del producto
        public int stock { get; set; } // Cantidad en inventario
        public bool Estado { get; set; } // Indica si el producto está activo o inactivo
        public int categoriaId { get; set; } // FK a la tabla Categorías

    }
}
