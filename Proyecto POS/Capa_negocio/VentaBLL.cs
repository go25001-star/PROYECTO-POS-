using Proyecto_POS.Capa_datos;
using Proyecto_POS.Capa_entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_negocio
{
    public class VentaBLL
    {
        public static Respuesta_Operacion ValidarVenta(Venta venta, List<Detalle_Venta> detalles)
        {
            // 1) Validar existencia del objeto Venta
            if (venta == null)
                return new Respuesta_Operacion { Exito = false, Mensaje = "Venta no válida." };

            // 2) Validar cliente
            if (venta.ClienteId <= 0)
                return new Respuesta_Operacion { Exito = false, Mensaje = "Debe seleccionar un cliente." };

            // 3) Validar tipo de pago
            if (venta.tipoPagoId <= 0)
                return new Respuesta_Operacion { Exito = false, Mensaje = "Debe seleccionar un tipo de pago." };

            // 4) Validar detalles
            if (detalles == null || detalles.Count == 0)
            {
                return new Respuesta_Operacion
                {
                    Exito = false,
                    Mensaje = "La venta debe contener al menos un producto."

                };
            }
            // 5) Validar montos
            if (venta.monto_total<= 0)
                return new Respuesta_Operacion { Exito = false, Mensaje = "El total de la venta debe ser mayor a cero." };

            // 6) Validar cada detalle
            foreach (var d in detalles)
            {
                // Validar cantidad
                if (d.cantidad <= 0)
                    return new Respuesta_Operacion
                    {
                        Exito = false,
                        Mensaje = $"La cantidad del producto ID {d.productoId} es inválida."
                    };

                // Validar precio
                if (d.precio_unitario <= 0)
                    return new Respuesta_Operacion
                    {
                        Exito = false,
                        Mensaje = $"Precio unitario inválido para el producto ID {d.productoId}"
                    };

                // Validar subtotal
                if (d.sub_total != d.cantidad * d.precio_unitario)
                    return new Respuesta_Operacion
                    {
                        Exito = false,
                        Mensaje = $"Subtotal incorrecto para el producto ID {d.productoId}."
                    };
                //validar el stock disponible 
                int stockActual = ProductoDAL.ObtenerStock(d.productoId);

                if (stockActual < d.cantidad) 
                {
                    return new Respuesta_Operacion
                    {
                        Exito = false,
                        Mensaje = $"Stock insuficiente para el producto ID {d.productoId}. Stock actual: {stockActual}, Cantidad solicitada: {d.cantidad}."
                    };

                }
            }
            // si todo esta bien la bll autorizaenviar a Dal transacional 
            return new Respuesta_Operacion
            {
                Exito = true,
                Mensaje = "Venta válida."
            };
        }
    }
}
