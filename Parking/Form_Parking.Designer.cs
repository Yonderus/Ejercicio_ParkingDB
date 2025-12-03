namespace Parking
{
    partial class parking_Inicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(parking_Inicio));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btbTiposVehiculos = new System.Windows.Forms.Button();
            this.btbVehiculos = new System.Windows.Forms.Button();
            this.btbSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("MS Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(41, 74);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(687, 28);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Bienvenido a la gestión del Parking Bocairent";
            // 
            // btbTiposVehiculos
            // 
            this.btbTiposVehiculos.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbTiposVehiculos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbTiposVehiculos.ForeColor = System.Drawing.Color.Blue;
            this.btbTiposVehiculos.Location = new System.Drawing.Point(221, 158);
            this.btbTiposVehiculos.Name = "btbTiposVehiculos";
            this.btbTiposVehiculos.Size = new System.Drawing.Size(332, 54);
            this.btbTiposVehiculos.TabIndex = 1;
            this.btbTiposVehiculos.Text = "Tipos de Vehículo";
            this.btbTiposVehiculos.UseVisualStyleBackColor = false;
            this.btbTiposVehiculos.Click += new System.EventHandler(this.btbTiposVehiculos_Click);
            // 
            // btbVehiculos
            // 
            this.btbVehiculos.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbVehiculos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbVehiculos.ForeColor = System.Drawing.Color.Blue;
            this.btbVehiculos.Location = new System.Drawing.Point(221, 243);
            this.btbVehiculos.Name = "btbVehiculos";
            this.btbVehiculos.Size = new System.Drawing.Size(332, 54);
            this.btbVehiculos.TabIndex = 2;
            this.btbVehiculos.Text = "Vehículos";
            this.btbVehiculos.UseVisualStyleBackColor = false;
            this.btbVehiculos.Click += new System.EventHandler(this.btbVehiculos_Click);
            // 
            // btbSalir
            // 
            this.btbSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btbSalir.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbSalir.ForeColor = System.Drawing.Color.Red;
            this.btbSalir.Location = new System.Drawing.Point(221, 328);
            this.btbSalir.Name = "btbSalir";
            this.btbSalir.Size = new System.Drawing.Size(332, 54);
            this.btbSalir.TabIndex = 3;
            this.btbSalir.Text = "Salir";
            this.btbSalir.UseVisualStyleBackColor = false;
            this.btbSalir.Click += new System.EventHandler(this.btbSalir_Click);
            // 
            // parking_Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btbSalir);
            this.Controls.Add(this.btbVehiculos);
            this.Controls.Add(this.btbTiposVehiculos);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "parking_Inicio";
            this.Text = "Parking";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btbTiposVehiculos;
        private System.Windows.Forms.Button btbVehiculos;
        private System.Windows.Forms.Button btbSalir;
    }
}

