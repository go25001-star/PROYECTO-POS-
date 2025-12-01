using Proyecto_POS.Capa_entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_datos
{
    public class Tipo_PagoDAL
    {
        public static List<TipoPago> Listar()
        {
            List<TipoPago> lista = new List<TipoPago>();

            using (SqlConnection con = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = "SELECT * FROM Metodos_pago";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new TipoPago
                            {
                                id = Convert.ToInt32(dr["Id"]),
                                nombre = dr["Nombre"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }

}

