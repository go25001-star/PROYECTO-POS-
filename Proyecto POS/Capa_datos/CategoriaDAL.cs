using Proyecto_POS.Capa_entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_POS.Capa_datos
{
    public class CategoriaDAL
    {
        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = "SELECT id, nombre FROM Categorias";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();

                    new SqlDataAdapter(cmd).Fill(dt);
                    // SqlDataAdapter ejecuta el SELECT y guarda el resultado en dt
                }
            }
            return dt;

        }
        public int Insertar(Categorias c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                // SCOPE_IDENTITY devuelve el ID recién insertado
                string sql = @"INSERT INTO Categorias (nombre)
                    VALUES (@nombre);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@nombre", c.nombre);
                    cn.Open();
                    // ExecuteScalar devuelve un solo valor (el ID)
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }

            }

        }
        public bool Actualizar(Categorias c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = @"UPDATE Categorias SET
                   nombre=@nombre
                   WHERE id=@id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id", c.id);
                    cmd.Parameters.AddWithValue("@nombre", c.nombre);
                    cn.Open();
                    // ExecuteNonQuery devuelve número de filas afectadas
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = "DELETE FROM Categorias WHERE id=@id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }

        }
        public DataTable Buscar(string filtro)
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = @"SELECT id, nombre
                               FROM Categorias
                               WHERE nombre LIKE @filtro 
                                  OR nombre LIKE @filtro";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    // %filtro% coincide con cualquier parte del texto
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    cn.Open();

                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            return dt;
        }
        public bool ExisteNombre(string nombre)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = "SELECT COUNT(*) FROM Categorias WHERE nombre = @nombre";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    cn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
        public bool ExisteNombreEnOtraCategoria(string nombre, int id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = @"SELECT COUNT(*) 
                               FROM Categorias
                               WHERE nombre = @nombre AND id != @id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@id", id);

                    cn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;


                }
            }
        }
        public bool TieneProductosAsociados(int idCategoria)
        {
            using (SqlConnection cn = new SqlConnection(Conexion_DB.cadena))
            {
                string sql = @"SELECT COUNT(*) 
                               FROM Productos 
                               WHERE id_categoria = @id_categoria";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id_Categoria", idCategoria);

                    cn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}

