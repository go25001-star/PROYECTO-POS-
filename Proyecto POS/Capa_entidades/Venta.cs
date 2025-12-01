using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_entidades
{
    public class Venta
    {
        public int id { get; set; } //PK autoincremental
        public DateTime fecha { get; set; } // Fecha de la venta
        public decimal monto_total { get; set; } // Monto total de la venta
        public int tipoPagoId { get; set; } // FK a la tabla TipoPago
        public int ClienteId { get; set; } // FK a la tabla Cliente
    }
}
