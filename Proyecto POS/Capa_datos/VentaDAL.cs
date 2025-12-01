using Proyecto_POS.Capa_entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_datos
{
    public class VentaDAL
    {
        public static (bool Exito, string Mensaje) RegistrarVentaTransaccional(Venta venta, List<Detalle_Venta> detalles)
        {
            using (SqlConnection con = new SqlConnection(Conexion_DB.cadena))
            {
                con.Open();
                SqlTransaction tx = con.BeginTransaction();
                try
                {
                    // 1) INSERTAR VENTA Y RECUPERAR ID
                    string sqlVentas = @"INSERT INTO Ventas (fecha, monto_total, id_cliente, id_metodo_pago) 
                                        VALUES (@fecha, @monto_total, @id_cliente, @id_metodo_pago); 
                                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(sqlVentas, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@fecha", venta.fecha);
                        cmd.Parameters.AddWithValue("@monto_total", venta.monto_total);
                        cmd.Parameters.AddWithValue("@id_cliente", venta.ClienteId);
                        cmd.Parameters.AddWithValue("@id_metodo_pago", venta.tipoPagoId);

                        venta.id = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2) INSERTAR DETALLES DE VENTA
                    string sqlDetalle = @"INSERT INTO Detalles_venta (cantidad, precio_unitario, sub_total, id_venta, id_producto) 
                                         VALUES (@cantidad, @precio_unitario, @sub_total, @id_venta, @id_producto);";

                    var acumulador = new Dictionary<int, int>();

                    foreach (var d in detalles)
                    {
                        using (SqlCommand cmdDet = new SqlCommand(sqlDetalle, con, tx))
                        {
                            cmdDet.Parameters.AddWithValue("@cantidad", d.cantidad);
                            cmdDet.Parameters.AddWithValue("@precio_unitario", d.precio_unitario);
                            cmdDet.Parameters.AddWithValue("@sub_total", d.sub_total);
                            cmdDet.Parameters.AddWithValue("@id_venta", venta.id);
                            cmdDet.Parameters.AddWithValue("@id_producto", d.productoId);

                            cmdDet.ExecuteNonQuery();
                        }

                        // Acumular cantidades por producto
                        if (!acumulador.ContainsKey(d.productoId))
                            acumulador[d.productoId] = 0;

                        acumulador[d.productoId] += d.cantidad;
                    }

                    // 3) ACTUALIZAR STOCK DE PRODUCTOS
                    string sqlStock = @"UPDATE Productos 
                                       SET stock = stock - @cantidad 
                                       WHERE id = @id_producto AND stock >= @cantidad;";

                    foreach (var item in acumulador)
                    {
                        using (SqlCommand cmdStock = new SqlCommand(sqlStock, con, tx))
                        {
                            cmdStock.Parameters.AddWithValue("@cantidad", item.Value);
                            cmdStock.Parameters.AddWithValue("@id_producto", item.Key);

                            int filasAfectadas = cmdStock.ExecuteNonQuery();

                            // Validar si hay stock suficiente
                            if (filasAfectadas == 0)
                            {
                                throw new Exception($"No hay suficiente stock para el producto con ID {item.Key}.");
                            }
                        }
                    }

                    // 4) CONFIRMAR TRANSACCIÓN
                    tx.Commit();
                    return (true, "Venta registrada con éxito. ID generado: " + venta.id);
                }
                catch (Exception ex)
                {
                    // Revertir cambios si hay error
                    tx.Rollback();
                    return (false, "Error al registrar la venta: " + ex.Message);
                }
            }
        }
    }
}