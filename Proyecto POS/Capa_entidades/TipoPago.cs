using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_entidades
{
    public class TipoPago
    {
        public int id { get; set; } //PK autoincremental
        public string nombre { get; set; } // Nombre del tipo de pago
    }
}
