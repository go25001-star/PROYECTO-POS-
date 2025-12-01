using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_entidades
{
    public class Detalle_Venta
    {
        public int id { get; set; } //PK autoincremental
        public int cantidad { get; set; }
        public decimal precio_unitario { get; set; }
        public decimal sub_total { get; set; }
        public int ventaId { get; set; } // FK a la tabla Venta
        public int productoId { get; set; } // FK a la tabla Producto
    }
}
