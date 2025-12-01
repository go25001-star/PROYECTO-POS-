using Proyecto_POS.Capa_datos;
using Proyecto_POS.Capa_entidades;
using Proyecto_POS.Capa_negocio;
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
    public partial class frmPruevas : Form
    {
        public frmPruevas()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnProbarPagos_Click(object sender, EventArgs e)
        {
            var pagos = Tipo_PagoDAL.Listar();
            MessageBox.Show("Tipos de pago: " + pagos.Count);


        }

        private void btnProbarStock_Click(object sender, EventArgs e)
        {
            int stock = ProductoDAL.ObtenerStock(1);
            MessageBox.Show("Stock del producto 1: " + stock);
        }

        private void btnProbarClientes_Click(object sender, EventArgs e)
        {
            var clientes = Cliente_DAL.ListarActivos();
            MessageBox.Show("Clientes activos: " + clientes.Count);

        }

        private void btnValidarVenta_Click(object sender, EventArgs e)
        {
            Venta venta = new Venta
            {
                fecha = DateTime.Now,
                monto_total = 5.00m,
                tipoPagoId = 1,
                ClienteId = 2
            };
            var detalles = new List<Detalle_Venta>
            {
                new Detalle_Venta()
                {
                    productoId = 1,
                    cantidad = 1,
                    precio_unitario = 5.00m,
                    sub_total = 5.00m

                } 
            };
            var r = VentaBLL.ValidarVenta(venta, detalles);
            MessageBox.Show(r.Mensaje);
        }

        private void btnProvarventa_Click(object sender, EventArgs e)
        {
            Venta venta = new Venta()
            {
                fecha = DateTime.Now,
                monto_total = 12.99m,
                ClienteId = 1, // Cliente: Juan Pérez (existe en tu BD)
                tipoPagoId = 1 // Efectivo (Metodos_pago id=1)
            };

            var detalles = new List<Detalle_Venta>()
    {
        new Detalle_Venta()
        {
            productoId = 1,  // Café Arábica Premium 1lb
            cantidad = 1,
            precio_unitario = 12.99m,
            sub_total = 12.99m
        }
    };

            var resultado = VentaDAL.RegistrarVentaTransaccional(venta, detalles);

            if (resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
