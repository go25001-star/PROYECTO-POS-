namespace Proyecto_POS.Capa_presentacion
{
    partial class Eliminar_C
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Eliminar_Categoria = new System.Windows.Forms.Button();
            this.Canlcelar = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(243, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Eliminar Categoria";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(131, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre:";
            // 
            // Eliminar_Categoria
            // 
            this.Eliminar_Categoria.BackColor = System.Drawing.Color.Chartreuse;
            this.Eliminar_Categoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Eliminar_Categoria.Location = new System.Drawing.Point(120, 368);
            this.Eliminar_Categoria.Name = "Eliminar_Categoria";
            this.Eliminar_Categoria.Size = new System.Drawing.Size(204, 45);
            this.Eliminar_Categoria.TabIndex = 2;
            this.Eliminar_Categoria.Text = "Eliminar categoria";
            this.Eliminar_Categoria.UseVisualStyleBackColor = false;
            this.Eliminar_Categoria.Click += new System.EventHandler(this.Eliminar_Categoria_Click);
            // 
            // Canlcelar
            // 
            this.Canlcelar.BackColor = System.Drawing.Color.Red;
            this.Canlcelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Canlcelar.Location = new System.Drawing.Point(458, 368);
            this.Canlcelar.Name = "Canlcelar";
            this.Canlcelar.Size = new System.Drawing.Size(204, 45);
            this.Canlcelar.TabIndex = 3;
            this.Canlcelar.Text = "Cancelar ";
            this.Canlcelar.UseVisualStyleBackColor = false;
            this.Canlcelar.Click += new System.EventHandler(this.Canlcelar_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Enabled = false;
            this.txtNombre.Location = new System.Drawing.Point(249, 200);
            this.txtNombre.Multiline = true;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(350, 41);
            this.txtNombre.TabIndex = 4;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // Eliminar_C
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SandyBrown;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.Canlcelar);
            this.Controls.Add(this.Eliminar_Categoria);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Eliminar_C";
            this.Text = "Eliminar";
            this.Load += new System.EventHandler(this.Eliminar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Eliminar_Categoria;
        private System.Windows.Forms.Button Canlcelar;
        private System.Windows.Forms.TextBox txtNombre;
    }
}