namespace Parking
{
    partial class Form_Tipo_Vehiculos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Tipo_Vehiculos));
            this.dgvTipoVehiculos = new System.Windows.Forms.DataGridView();
            this.lblTipoVehiculos = new System.Windows.Forms.Label();
            this.btbAgregar = new System.Windows.Forms.Button();
            this.btbEditar = new System.Windows.Forms.Button();
            this.btbEliminar = new System.Windows.Forms.Button();
            this.gpbDatosTipoVehiculo = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txbNombre = new System.Windows.Forms.TextBox();
            this.msAcciones = new System.Windows.Forms.MenuStrip();
            this.accionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tlsHerramientas = new System.Windows.Forms.ToolStrip();
            this.tlsbAgregar = new System.Windows.Forms.ToolStripButton();
            this.tlsbEditar = new System.Windows.Forms.ToolStripButton();
            this.tlsbEliminar = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoVehiculos)).BeginInit();
            this.gpbDatosTipoVehiculo.SuspendLayout();
            this.msAcciones.SuspendLayout();
            this.tlsHerramientas.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTipoVehiculos
            // 
            this.dgvTipoVehiculos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTipoVehiculos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTipoVehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTipoVehiculos.Location = new System.Drawing.Point(266, 104);
            this.dgvTipoVehiculos.Name = "dgvTipoVehiculos";
            this.dgvTipoVehiculos.ReadOnly = true;
            this.dgvTipoVehiculos.RowHeadersWidth = 51;
            this.dgvTipoVehiculos.RowTemplate.Height = 24;
            this.dgvTipoVehiculos.Size = new System.Drawing.Size(593, 369);
            this.dgvTipoVehiculos.TabIndex = 0;
            this.dgvTipoVehiculos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTipoVehiculos_CellClick);
            this.dgvTipoVehiculos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTipoVehiculos_CellContentClick);
            // 
            // lblTipoVehiculos
            // 
            this.lblTipoVehiculos.AutoSize = true;
            this.lblTipoVehiculos.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoVehiculos.Location = new System.Drawing.Point(300, 68);
            this.lblTipoVehiculos.Name = "lblTipoVehiculos";
            this.lblTipoVehiculos.Size = new System.Drawing.Size(537, 20);
            this.lblTipoVehiculos.TabIndex = 1;
            this.lblTipoVehiculos.Text = "Bienvenido a la gestión de los tipo de vehiculos";
            // 
            // btbAgregar
            // 
            this.btbAgregar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbAgregar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbAgregar.ForeColor = System.Drawing.Color.Blue;
            this.btbAgregar.Location = new System.Drawing.Point(45, 329);
            this.btbAgregar.Name = "btbAgregar";
            this.btbAgregar.Size = new System.Drawing.Size(177, 54);
            this.btbAgregar.TabIndex = 2;
            this.btbAgregar.Text = "Agregar";
            this.btbAgregar.UseVisualStyleBackColor = false;
            this.btbAgregar.Click += new System.EventHandler(this.btbAgregar_Click);
            // 
            // btbEditar
            // 
            this.btbEditar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbEditar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbEditar.ForeColor = System.Drawing.Color.Blue;
            this.btbEditar.Location = new System.Drawing.Point(45, 417);
            this.btbEditar.Name = "btbEditar";
            this.btbEditar.Size = new System.Drawing.Size(177, 56);
            this.btbEditar.TabIndex = 3;
            this.btbEditar.Text = "Editar";
            this.btbEditar.UseVisualStyleBackColor = false;
            this.btbEditar.Click += new System.EventHandler(this.btbEditar_Click);
            // 
            // btbEliminar
            // 
            this.btbEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btbEliminar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbEliminar.ForeColor = System.Drawing.Color.Red;
            this.btbEliminar.Location = new System.Drawing.Point(413, 479);
            this.btbEliminar.Name = "btbEliminar";
            this.btbEliminar.Size = new System.Drawing.Size(294, 46);
            this.btbEliminar.TabIndex = 4;
            this.btbEliminar.Text = "Eliminar";
            this.btbEliminar.UseVisualStyleBackColor = false;
            this.btbEliminar.Click += new System.EventHandler(this.btbEliminar_Click);
            // 
            // gpbDatosTipoVehiculo
            // 
            this.gpbDatosTipoVehiculo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gpbDatosTipoVehiculo.Controls.Add(this.label2);
            this.gpbDatosTipoVehiculo.Controls.Add(this.label1);
            this.gpbDatosTipoVehiculo.Controls.Add(this.textBox2);
            this.gpbDatosTipoVehiculo.Controls.Add(this.txbNombre);
            this.gpbDatosTipoVehiculo.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbDatosTipoVehiculo.Location = new System.Drawing.Point(13, 104);
            this.gpbDatosTipoVehiculo.Name = "gpbDatosTipoVehiculo";
            this.gpbDatosTipoVehiculo.Size = new System.Drawing.Size(247, 204);
            this.gpbDatosTipoVehiculo.TabIndex = 5;
            this.gpbDatosTipoVehiculo.TabStop = false;
            this.gpbDatosTipoVehiculo.Text = "Introduce los datos:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 17);
            this.label2.TabIndex = 7;
            this.label2.Text = "Tarifa hora:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "Nombre:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(18, 155);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(214, 24);
            this.textBox2.TabIndex = 1;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txbNombre
            // 
            this.txbNombre.Location = new System.Drawing.Point(18, 74);
            this.txbNombre.Name = "txbNombre";
            this.txbNombre.Size = new System.Drawing.Size(214, 24);
            this.txbNombre.TabIndex = 0;
            this.txbNombre.TextChanged += new System.EventHandler(this.txbNombre_TextChanged);
            // 
            // msAcciones
            // 
            this.msAcciones.BackColor = System.Drawing.SystemColors.Control;
            this.msAcciones.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msAcciones.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.accionesToolStripMenuItem});
            this.msAcciones.Location = new System.Drawing.Point(0, 0);
            this.msAcciones.Name = "msAcciones";
            this.msAcciones.Size = new System.Drawing.Size(882, 28);
            this.msAcciones.TabIndex = 6;
            this.msAcciones.Text = "menuStrip1";
            // 
            // accionesToolStripMenuItem
            // 
            this.accionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarToolStripMenuItem,
            this.editarToolStripMenuItem,
            this.eliminarToolStripMenuItem});
            this.accionesToolStripMenuItem.Name = "accionesToolStripMenuItem";
            this.accionesToolStripMenuItem.Size = new System.Drawing.Size(82, 24);
            this.accionesToolStripMenuItem.Text = "Acciones";
            // 
            // agregarToolStripMenuItem
            // 
            this.agregarToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("agregarToolStripMenuItem.Image")));
            this.agregarToolStripMenuItem.Name = "agregarToolStripMenuItem";
            this.agregarToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.agregarToolStripMenuItem.Text = "Agregar";
            this.agregarToolStripMenuItem.Click += new System.EventHandler(this.agregarToolStripMenuItem_Click);
            // 
            // editarToolStripMenuItem
            // 
            this.editarToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("editarToolStripMenuItem.Image")));
            this.editarToolStripMenuItem.Name = "editarToolStripMenuItem";
            this.editarToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.editarToolStripMenuItem.Text = "Editar";
            this.editarToolStripMenuItem.Click += new System.EventHandler(this.editarToolStripMenuItem_Click);
            // 
            // eliminarToolStripMenuItem
            // 
            this.eliminarToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("eliminarToolStripMenuItem.Image")));
            this.eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            this.eliminarToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.eliminarToolStripMenuItem.Text = "Eliminar";
            this.eliminarToolStripMenuItem.Click += new System.EventHandler(this.eliminarToolStripMenuItem_Click);
            // 
            // tlsHerramientas
            // 
            this.tlsHerramientas.BackColor = System.Drawing.SystemColors.ControlLight;
            this.tlsHerramientas.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tlsHerramientas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlsbAgregar,
            this.tlsbEditar,
            this.tlsbEliminar});
            this.tlsHerramientas.Location = new System.Drawing.Point(0, 28);
            this.tlsHerramientas.Name = "tlsHerramientas";
            this.tlsHerramientas.Size = new System.Drawing.Size(882, 27);
            this.tlsHerramientas.TabIndex = 7;
            this.tlsHerramientas.Text = "toolStrip1";
            // 
            // tlsbAgregar
            // 
            this.tlsbAgregar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlsbAgregar.Image = ((System.Drawing.Image)(resources.GetObject("tlsbAgregar.Image")));
            this.tlsbAgregar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlsbAgregar.Name = "tlsbAgregar";
            this.tlsbAgregar.Size = new System.Drawing.Size(29, 24);
            this.tlsbAgregar.Text = "Agregar";
            this.tlsbAgregar.Click += new System.EventHandler(this.tlsbAgregar_Click);
            // 
            // tlsbEditar
            // 
            this.tlsbEditar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlsbEditar.Image = ((System.Drawing.Image)(resources.GetObject("tlsbEditar.Image")));
            this.tlsbEditar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlsbEditar.Name = "tlsbEditar";
            this.tlsbEditar.Size = new System.Drawing.Size(29, 24);
            this.tlsbEditar.Text = "Editar";
            this.tlsbEditar.Click += new System.EventHandler(this.tlsbEditar_Click);
            // 
            // tlsbEliminar
            // 
            this.tlsbEliminar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlsbEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tlsbEliminar.Image")));
            this.tlsbEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlsbEliminar.Name = "tlsbEliminar";
            this.tlsbEliminar.Size = new System.Drawing.Size(29, 24);
            this.tlsbEliminar.Text = "Eliminar";
            this.tlsbEliminar.Click += new System.EventHandler(this.tlsbEliminar_Click);
            // 
            // Form_Tipo_Vehiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(882, 535);
            this.Controls.Add(this.tlsHerramientas);
            this.Controls.Add(this.gpbDatosTipoVehiculo);
            this.Controls.Add(this.btbEliminar);
            this.Controls.Add(this.btbEditar);
            this.Controls.Add(this.btbAgregar);
            this.Controls.Add(this.lblTipoVehiculos);
            this.Controls.Add(this.dgvTipoVehiculos);
            this.Controls.Add(this.msAcciones);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.msAcciones;
            this.Name = "Form_Tipo_Vehiculos";
            this.Text = "Form_Tipo_Vehiculos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipoVehiculos)).EndInit();
            this.gpbDatosTipoVehiculo.ResumeLayout(false);
            this.gpbDatosTipoVehiculo.PerformLayout();
            this.msAcciones.ResumeLayout(false);
            this.msAcciones.PerformLayout();
            this.tlsHerramientas.ResumeLayout(false);
            this.tlsHerramientas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTipoVehiculos;
        private System.Windows.Forms.Label lblTipoVehiculos;
        private System.Windows.Forms.Button btbAgregar;
        private System.Windows.Forms.Button btbEditar;
        private System.Windows.Forms.Button btbEliminar;
        private System.Windows.Forms.GroupBox gpbDatosTipoVehiculo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txbNombre;
        private System.Windows.Forms.MenuStrip msAcciones;
        private System.Windows.Forms.ToolStripMenuItem accionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarToolStripMenuItem;
        private System.Windows.Forms.ToolStrip tlsHerramientas;
        private System.Windows.Forms.ToolStripButton tlsbAgregar;
        private System.Windows.Forms.ToolStripButton tlsbEditar;
        private System.Windows.Forms.ToolStripButton tlsbEliminar;
    }
}