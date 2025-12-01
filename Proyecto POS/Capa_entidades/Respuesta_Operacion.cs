using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_entidades
{
    public class Respuesta_Operacion
    {
        //sera utilizada par amandar mensajes entre las capas, sera mas util para las validaciones que se hagan 
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
    }
}
