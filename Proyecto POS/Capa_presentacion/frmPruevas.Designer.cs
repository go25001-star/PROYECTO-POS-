namespace Proyecto_POS.Capa_presentacion
{
    partial class frmPruevas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnProbarStock = new System.Windows.Forms.Button();
            this.btnProbarPagos = new System.Windows.Forms.Button();
            this.btnProbarClientes = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnValidarVenta = new System.Windows.Forms.Button();
            this.btnProvarventa = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProbarStock
            // 
            this.btnProbarStock.Location = new System.Drawing.Point(88, 131);
            this.btnProbarStock.Name = "btnProbarStock";
            this.btnProbarStock.Size = new System.Drawing.Size(179, 44);
            this.btnProbarStock.TabIndex = 0;
            this.btnProbarStock.Text = "STOCK";
            this.btnProbarStock.UseVisualStyleBackColor = true;
            this.btnProbarStock.Click += new System.EventHandler(this.btnProbarStock_Click);
            // 
            // btnProbarPagos
            // 
            this.btnProbarPagos.Location = new System.Drawing.Point(583, 131);
            this.btnProbarPagos.Name = "btnProbarPagos";
            this.btnProbarPagos.Size = new System.Drawing.Size(168, 44);
            this.btnProbarPagos.TabIndex = 2;
            this.btnProbarPagos.Text = "PAGOS";
            this.btnProbarPagos.UseVisualStyleBackColor = true;
            this.btnProbarPagos.Click += new System.EventHandler(this.btnProbarPagos_Click);
            // 
            // btnProbarClientes
            // 
            this.btnProbarClientes.Location = new System.Drawing.Point(338, 131);
            this.btnProbarClientes.Name = "btnProbarClientes";
            this.btnProbarClientes.Size = new System.Drawing.Size(176, 44);
            this.btnProbarClientes.TabIndex = 3;
            this.btnProbarClientes.Text = "CLIENTES";
            this.btnProbarClientes.UseVisualStyleBackColor = true;
            this.btnProbarClientes.Click += new System.EventHandler(this.btnProbarClientes_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(848, 131);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(168, 44);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnValidarVenta
            // 
            this.btnValidarVenta.Location = new System.Drawing.Point(75, 247);
            this.btnValidarVenta.Name = "btnValidarVenta";
            this.btnValidarVenta.Size = new System.Drawing.Size(208, 47);
            this.btnValidarVenta.TabIndex = 5;
            this.btnValidarVenta.Text = "validar venta ";
            this.btnValidarVenta.UseVisualStyleBackColor = true;
            this.btnValidarVenta.Click += new System.EventHandler(this.btnValidarVenta_Click);
            // 
            // btnProvarventa
            // 
            this.btnProvarventa.Location = new System.Drawing.Point(361, 247);
            this.btnProvarventa.Name = "btnProvarventa";
            this.btnProvarventa.Size = new System.Drawing.Size(201, 47);
            this.btnProvarventa.TabIndex = 6;
            this.btnProvarventa.Text = "provar venta rapida";
            this.btnProvarventa.UseVisualStyleBackColor = true;
            this.btnProvarventa.Click += new System.EventHandler(this.btnProvarventa_Click);
            // 
            // frmPruevas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1208, 356);
            this.Controls.Add(this.btnProvarventa);
            this.Controls.Add(this.btnValidarVenta);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnProbarClientes);
            this.Controls.Add(this.btnProbarPagos);
            this.Controls.Add(this.btnProbarStock);
            this.Name = "frmPruevas";
            this.Text = "frmPruevas";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProbarStock;
        private System.Windows.Forms.Button btnProbarPagos;
        private System.Windows.Forms.Button btnProbarClientes;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnValidarVenta;
        private System.Windows.Forms.Button btnProvarventa;
    }
}