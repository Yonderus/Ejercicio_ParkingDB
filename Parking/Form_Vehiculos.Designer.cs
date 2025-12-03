namespace Parking
{
    partial class Form_Vehiculos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Vehiculos));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.accionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAgregar = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEditar = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEliminar = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFiltrar = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tlsbAgregar = new System.Windows.Forms.ToolStripButton();
            this.tlsbEditar = new System.Windows.Forms.ToolStripButton();
            this.tlsbEliminar = new System.Windows.Forms.ToolStripButton();
            this.tlsbFiltrar = new System.Windows.Forms.ToolStripButton();
            this.dgvVehiculos = new System.Windows.Forms.DataGridView();
            this.lblVehiculos = new System.Windows.Forms.Label();
            this.btbAgregar = new System.Windows.Forms.Button();
            this.btbEditar = new System.Windows.Forms.Button();
            this.btbEliminar = new System.Windows.Forms.Button();
            this.gpbIntroducirDatos = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTipoVehiculo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbModelo = new System.Windows.Forms.TextBox();
            this.tbMarca = new System.Windows.Forms.TextBox();
            this.tbMatriculaIntroducir = new System.Windows.Forms.TextBox();
            this.btbFiltrar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbMatriculaFiltrar = new System.Windows.Forms.TextBox();
            this.btbQuitarFiltro = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehiculos)).BeginInit();
            this.gpbIntroducirDatos.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.accionesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1024, 25);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // accionesToolStripMenuItem
            // 
            this.accionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAgregar,
            this.tsmiEditar,
            this.tsmiEliminar,
            this.tsmiFiltrar});
            this.accionesToolStripMenuItem.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accionesToolStripMenuItem.Name = "accionesToolStripMenuItem";
            this.accionesToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.accionesToolStripMenuItem.Text = "Acciones";
            // 
            // tsmiAgregar
            // 
            this.tsmiAgregar.Image = ((System.Drawing.Image)(resources.GetObject("tsmiAgregar.Image")));
            this.tsmiAgregar.Name = "tsmiAgregar";
            this.tsmiAgregar.Size = new System.Drawing.Size(224, 26);
            this.tsmiAgregar.Text = "Agregar";
            this.tsmiAgregar.Click += new System.EventHandler(this.tsmiAgregar_Click);
            // 
            // tsmiEditar
            // 
            this.tsmiEditar.Image = ((System.Drawing.Image)(resources.GetObject("tsmiEditar.Image")));
            this.tsmiEditar.Name = "tsmiEditar";
            this.tsmiEditar.Size = new System.Drawing.Size(224, 26);
            this.tsmiEditar.Text = "Editar";
            this.tsmiEditar.Click += new System.EventHandler(this.tsmiEditar_Click);
            // 
            // tsmiEliminar
            // 
            this.tsmiEliminar.Image = ((System.Drawing.Image)(resources.GetObject("tsmiEliminar.Image")));
            this.tsmiEliminar.Name = "tsmiEliminar";
            this.tsmiEliminar.Size = new System.Drawing.Size(224, 26);
            this.tsmiEliminar.Text = "Eliminar";
            this.tsmiEliminar.Click += new System.EventHandler(this.tsmiEliminar_Click);
            // 
            // tsmiFiltrar
            // 
            this.tsmiFiltrar.Image = ((System.Drawing.Image)(resources.GetObject("tsmiFiltrar.Image")));
            this.tsmiFiltrar.Name = "tsmiFiltrar";
            this.tsmiFiltrar.Size = new System.Drawing.Size(224, 26);
            this.tsmiFiltrar.Text = "Filtrar";
            this.tsmiFiltrar.Click += new System.EventHandler(this.tsmiFiltrar_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlsbAgregar,
            this.tlsbEditar,
            this.tlsbEliminar,
            this.tlsbFiltrar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 25);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1024, 27);
            this.toolStrip1.TabIndex = 8;
            this.toolStrip1.Text = "toolStrip1";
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
            // tlsbFiltrar
            // 
            this.tlsbFiltrar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlsbFiltrar.Image = ((System.Drawing.Image)(resources.GetObject("tlsbFiltrar.Image")));
            this.tlsbFiltrar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlsbFiltrar.Name = "tlsbFiltrar";
            this.tlsbFiltrar.Size = new System.Drawing.Size(29, 24);
            this.tlsbFiltrar.Text = "Filtrar";
            this.tlsbFiltrar.Click += new System.EventHandler(this.tlsbFiltrar_Click);
            // 
            // dgvVehiculos
            // 
            this.dgvVehiculos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehiculos.Location = new System.Drawing.Point(14, 128);
            this.dgvVehiculos.Name = "dgvVehiculos";
            this.dgvVehiculos.RowHeadersWidth = 51;
            this.dgvVehiculos.RowTemplate.Height = 24;
            this.dgvVehiculos.Size = new System.Drawing.Size(774, 285);
            this.dgvVehiculos.TabIndex = 9;
            this.dgvVehiculos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehiculos_CellClick);
            this.dgvVehiculos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehiculos_CellContentClick);
            // 
            // lblVehiculos
            // 
            this.lblVehiculos.AutoSize = true;
            this.lblVehiculos.Font = new System.Drawing.Font("MS Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehiculos.Location = new System.Drawing.Point(17, 76);
            this.lblVehiculos.Name = "lblVehiculos";
            this.lblVehiculos.Size = new System.Drawing.Size(733, 30);
            this.lblVehiculos.TabIndex = 10;
            this.lblVehiculos.Text = "¡Bienvenido a la gestión de los de vehiculos!";
            // 
            // btbAgregar
            // 
            this.btbAgregar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbAgregar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbAgregar.ForeColor = System.Drawing.Color.Blue;
            this.btbAgregar.Location = new System.Drawing.Point(818, 433);
            this.btbAgregar.Name = "btbAgregar";
            this.btbAgregar.Size = new System.Drawing.Size(177, 54);
            this.btbAgregar.TabIndex = 11;
            this.btbAgregar.Text = "Agregar";
            this.btbAgregar.UseVisualStyleBackColor = false;
            this.btbAgregar.Click += new System.EventHandler(this.btbAgregar_Click);
            // 
            // btbEditar
            // 
            this.btbEditar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btbEditar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbEditar.ForeColor = System.Drawing.Color.Blue;
            this.btbEditar.Location = new System.Drawing.Point(818, 506);
            this.btbEditar.Name = "btbEditar";
            this.btbEditar.Size = new System.Drawing.Size(177, 56);
            this.btbEditar.TabIndex = 12;
            this.btbEditar.Text = "Editar";
            this.btbEditar.UseVisualStyleBackColor = false;
            this.btbEditar.Click += new System.EventHandler(this.btbEditar_Click);
            // 
            // btbEliminar
            // 
            this.btbEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btbEliminar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbEliminar.ForeColor = System.Drawing.Color.Red;
            this.btbEliminar.Location = new System.Drawing.Point(818, 578);
            this.btbEliminar.Name = "btbEliminar";
            this.btbEliminar.Size = new System.Drawing.Size(177, 54);
            this.btbEliminar.TabIndex = 13;
            this.btbEliminar.Text = "Eliminar";
            this.btbEliminar.UseVisualStyleBackColor = false;
            this.btbEliminar.Click += new System.EventHandler(this.btbEliminar_Click);
            // 
            // gpbIntroducirDatos
            // 
            this.gpbIntroducirDatos.BackColor = System.Drawing.SystemColors.Control;
            this.gpbIntroducirDatos.Controls.Add(this.label4);
            this.gpbIntroducirDatos.Controls.Add(this.cmbTipoVehiculo);
            this.gpbIntroducirDatos.Controls.Add(this.label3);
            this.gpbIntroducirDatos.Controls.Add(this.label2);
            this.gpbIntroducirDatos.Controls.Add(this.label1);
            this.gpbIntroducirDatos.Controls.Add(this.tbModelo);
            this.gpbIntroducirDatos.Controls.Add(this.tbMarca);
            this.gpbIntroducirDatos.Controls.Add(this.tbMatriculaIntroducir);
            this.gpbIntroducirDatos.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbIntroducirDatos.Location = new System.Drawing.Point(14, 423);
            this.gpbIntroducirDatos.Name = "gpbIntroducirDatos";
            this.gpbIntroducirDatos.Size = new System.Drawing.Size(774, 195);
            this.gpbIntroducirDatos.TabIndex = 14;
            this.gpbIntroducirDatos.TabStop = false;
            this.gpbIntroducirDatos.Text = "Introducir datos:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tipo Vehiculo:";
            // 
            // cmbTipoVehiculo
            // 
            this.cmbTipoVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoVehiculo.FormattingEnabled = true;
            this.cmbTipoVehiculo.Location = new System.Drawing.Point(9, 142);
            this.cmbTipoVehiculo.Name = "cmbTipoVehiculo";
            this.cmbTipoVehiculo.Size = new System.Drawing.Size(235, 25);
            this.cmbTipoVehiculo.TabIndex = 6;
            this.cmbTipoVehiculo.SelectedIndexChanged += new System.EventHandler(this.cmbTipoVehiculo_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(527, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Modelo:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(266, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Marca:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Matrícula: (OBLIGATORIO)";
            // 
            // tbModelo
            // 
            this.tbModelo.Location = new System.Drawing.Point(530, 67);
            this.tbModelo.Name = "tbModelo";
            this.tbModelo.Size = new System.Drawing.Size(238, 24);
            this.tbModelo.TabIndex = 2;
            this.tbModelo.TextChanged += new System.EventHandler(this.tbModelo_TextChanged);
            // 
            // tbMarca
            // 
            this.tbMarca.Location = new System.Drawing.Point(266, 67);
            this.tbMarca.Name = "tbMarca";
            this.tbMarca.Size = new System.Drawing.Size(238, 24);
            this.tbMarca.TabIndex = 1;
            this.tbMarca.TextChanged += new System.EventHandler(this.tbMarca_TextChanged);
            // 
            // tbMatriculaIntroducir
            // 
            this.tbMatriculaIntroducir.Location = new System.Drawing.Point(6, 67);
            this.tbMatriculaIntroducir.Name = "tbMatriculaIntroducir";
            this.tbMatriculaIntroducir.Size = new System.Drawing.Size(238, 24);
            this.tbMatriculaIntroducir.TabIndex = 0;
            this.tbMatriculaIntroducir.TextChanged += new System.EventHandler(this.tbMatriculaIntroducir_TextChanged);
            // 
            // btbFiltrar
            // 
            this.btbFiltrar.BackColor = System.Drawing.SystemColors.Info;
            this.btbFiltrar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbFiltrar.ForeColor = System.Drawing.Color.Black;
            this.btbFiltrar.Location = new System.Drawing.Point(23, 141);
            this.btbFiltrar.Name = "btbFiltrar";
            this.btbFiltrar.Size = new System.Drawing.Size(177, 56);
            this.btbFiltrar.TabIndex = 15;
            this.btbFiltrar.Text = "Filtrar";
            this.btbFiltrar.UseVisualStyleBackColor = false;
            this.btbFiltrar.Click += new System.EventHandler(this.btbFiltrar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.btbQuitarFiltro);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btbFiltrar);
            this.groupBox1.Controls.Add(this.tbMatriculaFiltrar);
            this.groupBox1.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(795, 128);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 285);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filtrar matrícula:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 17);
            this.label5.TabIndex = 1;
            this.label5.Text = "Matrícula:";
            // 
            // tbMatriculaFiltrar
            // 
            this.tbMatriculaFiltrar.Location = new System.Drawing.Point(6, 79);
            this.tbMatriculaFiltrar.Name = "tbMatriculaFiltrar";
            this.tbMatriculaFiltrar.Size = new System.Drawing.Size(204, 24);
            this.tbMatriculaFiltrar.TabIndex = 0;
            this.tbMatriculaFiltrar.TextChanged += new System.EventHandler(this.tbMatriculaFiltrar_TextChanged);
            // 
            // btbQuitarFiltro
            // 
            this.btbQuitarFiltro.BackColor = System.Drawing.SystemColors.Info;
            this.btbQuitarFiltro.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbQuitarFiltro.ForeColor = System.Drawing.Color.Black;
            this.btbQuitarFiltro.Location = new System.Drawing.Point(23, 213);
            this.btbQuitarFiltro.Name = "btbQuitarFiltro";
            this.btbQuitarFiltro.Size = new System.Drawing.Size(177, 56);
            this.btbQuitarFiltro.TabIndex = 16;
            this.btbQuitarFiltro.Text = "Quitar Filtro";
            this.btbQuitarFiltro.UseVisualStyleBackColor = false;
            this.btbQuitarFiltro.Click += new System.EventHandler(this.btbQuitarFiltro_Click);
            // 
            // Form_Vehiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1024, 642);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gpbIntroducirDatos);
            this.Controls.Add(this.btbEliminar);
            this.Controls.Add(this.btbEditar);
            this.Controls.Add(this.btbAgregar);
            this.Controls.Add(this.lblVehiculos);
            this.Controls.Add(this.dgvVehiculos);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form_Vehiculos";
            this.Text = "Form_Vehiculos";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehiculos)).EndInit();
            this.gpbIntroducirDatos.ResumeLayout(false);
            this.gpbIntroducirDatos.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem accionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiAgregar;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditar;
        private System.Windows.Forms.ToolStripMenuItem tsmiEliminar;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tlsbAgregar;
        private System.Windows.Forms.ToolStripButton tlsbEditar;
        private System.Windows.Forms.ToolStripButton tlsbEliminar;
        private System.Windows.Forms.DataGridView dgvVehiculos;
        private System.Windows.Forms.Label lblVehiculos;
        private System.Windows.Forms.Button btbAgregar;
        private System.Windows.Forms.Button btbEditar;
        private System.Windows.Forms.Button btbEliminar;
        private System.Windows.Forms.GroupBox gpbIntroducirDatos;
        private System.Windows.Forms.TextBox tbModelo;
        private System.Windows.Forms.TextBox tbMarca;
        private System.Windows.Forms.TextBox tbMatriculaIntroducir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbTipoVehiculo;
        private System.Windows.Forms.Button btbFiltrar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbMatriculaFiltrar;
        private System.Windows.Forms.ToolStripMenuItem tsmiFiltrar;
        private System.Windows.Forms.ToolStripButton tlsbFiltrar;
        private System.Windows.Forms.Button btbQuitarFiltro;
    }
}