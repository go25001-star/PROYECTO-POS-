using Proyecto_POS.Capa_negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_POS.Capa_presentacion
{
    public partial class Eliminar_C : Form
    {
        public int id { get; set; }
        public string nombre { get; set; }

        CategoriaBLL bll = new CategoriaBLL();

        public Eliminar_C()
        {
            InitializeComponent();
        }

        private void Eliminar_Load(object sender, EventArgs e)
        {
            txtNombre.Text = nombre;
        }

        private void Eliminar_Categoria_Click(object sender, EventArgs e)
        {
            try 
            {
                var r = MessageBox.Show($"¿Está seguro de eliminar la categoría " + nombre + "?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2);

                if (r == DialogResult.No)
                    return;

                        bll.Eliminar(id);
                MessageBox.Show("Categoría eliminada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();

            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // Violación de clave foránea
                {
                    MessageBox.Show("No se puede eliminar la categoría porque está asociada a productos existentes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Error al eliminar la categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
         
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Inesperado " + ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Canlcelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
