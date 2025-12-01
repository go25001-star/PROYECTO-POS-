using Proyecto_POS.Capa_entidades;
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
    public partial class CategoriaGestion : Form
    {
        public string Modo { get; set; }
        public int id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        CategoriaBLL bll = new CategoriaBLL();
        public CategoriaGestion()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CategoriaGestion_Load(object sender, EventArgs e)
        {
            if (Modo == "Nuevo")
            {
                lblTitulo.Text = "Nueva Categoria";

            }
            else
            {
                lblTitulo.Text = "Modificar Categoria";
                txtNombre.Text = Nombre;
                

            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre de la categoría es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Categorias c = new Categorias
                {
                    id = this.id,
                    nombre = txtNombre.Text,
                };
                bll.Guardar(c);
                MessageBox.Show("Categoría guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();

            }
            catch (SqlException ex)
            {
              
                MessageBox.Show("Error al interactuar con la base de datos " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
