namespace Proyecto_POS.Capa_presentacion
{
    partial class PRUEVA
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
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnProbarClientes = new System.Windows.Forms.Button();
            this.btnprobarpagos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProbarStock
            // 
            this.btnProbarStock.Location = new System.Drawing.Point(446, 107);
            this.btnProbarStock.Name = "btnProbarStock";
            this.btnProbarStock.Size = new System.Drawing.Size(121, 35);
            this.btnProbarStock.TabIndex = 0;
            this.btnProbarStock.Text = "Stock";
            this.btnProbarStock.UseVisualStyleBackColor = true;
            this.btnProbarStock.Click += new System.EventHandler(this.btnProbarStock_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(627, 107);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(121, 35);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnProbarClientes
            // 
            this.btnProbarClientes.Location = new System.Drawing.Point(250, 107);
            this.btnProbarClientes.Name = "btnProbarClientes";
            this.btnProbarClientes.Size = new System.Drawing.Size(126, 35);
            this.btnProbarClientes.TabIndex = 2;
            this.btnProbarClientes.Text = "Clientes";
            this.btnProbarClientes.UseVisualStyleBackColor = true;
            this.btnProbarClientes.Click += new System.EventHandler(this.btnProbarClientes_Click);
            // 
            // btnprobarpagos
            // 
            this.btnprobarpagos.Location = new System.Drawing.Point(88, 107);
            this.btnprobarpagos.Name = "btnprobarpagos";
            this.btnprobarpagos.Size = new System.Drawing.Size(122, 35);
            this.btnprobarpagos.TabIndex = 3;
            this.btnprobarpagos.Text = "probar pagos";
            this.btnprobarpagos.UseVisualStyleBackColor = true;
            this.btnprobarpagos.Click += new System.EventHandler(this.button4_Click);
            // 
            // PRUEVA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 285);
            this.Controls.Add(this.btnprobarpagos);
            this.Controls.Add(this.btnProbarClientes);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnProbarStock);
            this.Name = "PRUEVA";
            this.Text = "productos";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProbarStock;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnProbarClientes;
        private System.Windows.Forms.Button btnprobarpagos;
    }
}