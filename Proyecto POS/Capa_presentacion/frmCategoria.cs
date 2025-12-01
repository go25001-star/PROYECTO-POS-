using Proyecto_POS.Capa_negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_POS.Capa_presentacion
{
    public partial class frmCategoria : Form
    {
        CategoriaBLL bll = new CategoriaBLL();
        int categoriaid = 0;
        //esto guerda el id seleccionado
        string modo = "Nuevo";
        public frmCategoria()
        {
            InitializeComponent();
        }

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            CagarDatos();
            HabilitarBotones();

            
        }
        void HabilitarBotones()
        {
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvCategorias.ClearSelection();
            dgvCategorias.SelectionChanged += (s, e)=>
            {
                bool filaSeleccionada = dgvCategorias.SelectedRows.Count > 0;
                btnEditar.Enabled = filaSeleccionada;
                btnEliminar.Enabled = filaSeleccionada;

            };
        }
        void CagarDatos()
        {
            dgvCategorias.DataSource = bll.Listar();
            dgvCategorias.ClearSelection();
            categoriaid = 0;//reinicia el id seleccionado
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvCategorias.DataSource = bll.Buscar(txtBuscar.Text);
        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //paraclikiar una fila valida 
            if (e.RowIndex >= 0) 
            { 
                categoriaid = Convert.ToInt32(dgvCategorias.Rows[e.RowIndex].Cells["id"].Value);

            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CategoriaGestion frm = new CategoriaGestion();
            frm.Modo = "Nuevo";
            frm.id = 0;
            frm.ShowDialog();
            CagarDatos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (categoriaid == 0) 
            {
                MessageBox.Show("Seleccione una categoría para editar.","Informacion",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }
            CategoriaGestion frm = new CategoriaGestion();
            frm.Modo = "editar";
            frm.id = categoriaid;
            frm.Nombre = dgvCategorias.SelectedRows[0].Cells["nombre"].Value.ToString();
            frm.ShowDialog();
            CagarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (categoriaid == 0)
            {
                MessageBox.Show("Seleccione una categoría para eliminar.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Eliminar_C frm = new Eliminar_C();
            frm.id = categoriaid;
            frm.nombre = dgvCategorias.SelectedRows[0].Cells["nombre"].Value.ToString();
            frm.ShowDialog();
            CagarDatos();
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                categoriaid = Convert.ToInt32(dgvCategorias.Rows[e.RowIndex].Cells["id"].Value);
            
            }

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
