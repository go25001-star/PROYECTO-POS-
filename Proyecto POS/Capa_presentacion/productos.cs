using Proyecto_POS.Capa_datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_POS.Capa_presentacion
{
    public partial class PRUEVA : Form
    {
        public PRUEVA()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var pagos = Tipo_PagoDAL.Listar();
            MessageBox.Show("Tipos de pago: " + pagos.Count);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnProbarStock_Click(object sender, EventArgs e)
        {
            int stock = ProductoDAL.ObtenerStock(1);//probar con un id real 
            MessageBox.Show("El stock del producto es: " + stock);
        }

        private void btnProbarClientes_Click(object sender, EventArgs e)
        {
            var clientes = Cliente_DAL.ListarActivos();
            MessageBox.Show("Clientes activos: " + clientes.Count);

        }
    }
}
