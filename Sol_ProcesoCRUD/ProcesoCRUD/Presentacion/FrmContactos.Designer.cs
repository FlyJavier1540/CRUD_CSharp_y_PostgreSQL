namespace ProcesoCRUD.Presentacion
{
    partial class FrmContactos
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
			this.pnlTitulo = new System.Windows.Forms.FlowLayoutPanel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.label1 = new System.Windows.Forms.Label();
			this.pnlTareas = new System.Windows.Forms.FlowLayoutPanel();
			this.btnNuevo = new System.Windows.Forms.Button();
			this.btnActualizar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.pnlTrabajo = new System.Windows.Forms.FlowLayoutPanel();
			this.label2 = new System.Windows.Forms.Label();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtNroMovil = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.txtCorreo = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.dtFechaNac = new System.Windows.Forms.DateTimePicker();
			this.label6 = new System.Windows.Forms.Label();
			this.cbxCargo = new System.Windows.Forms.ComboBox();
			this.btnCancelar = new System.Windows.Forms.Button();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.dtListado = new System.Windows.Forms.DataGridView();
			this.label7 = new System.Windows.Forms.Label();
			this.txtBuscar = new System.Windows.Forms.TextBox();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.pnlTitulo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.pnlTareas.SuspendLayout();
			this.pnlTrabajo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dtListado)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlTitulo
			// 
			this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(93)))), ((int)(((byte)(142)))));
			this.pnlTitulo.Controls.Add(this.pictureBox1);
			this.pnlTitulo.Controls.Add(this.label1);
			this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlTitulo.Location = new System.Drawing.Point(0, 0);
			this.pnlTitulo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pnlTitulo.Name = "pnlTitulo";
			this.pnlTitulo.Size = new System.Drawing.Size(1000, 82);
			this.pnlTitulo.TabIndex = 0;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = global::ProcesoCRUD.Properties.Resources.Users2_371723;
			this.pictureBox1.Location = new System.Drawing.Point(3, 2);
			this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(111, 79);
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(218)))), ((int)(((byte)(121)))));
			this.label1.Location = new System.Drawing.Point(120, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(402, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mantenimiento de Contactos";
			// 
			// pnlTareas
			// 
			this.pnlTareas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(243)))));
			this.pnlTareas.Controls.Add(this.btnNuevo);
			this.pnlTareas.Controls.Add(this.btnActualizar);
			this.pnlTareas.Controls.Add(this.btnEliminar);
			this.pnlTareas.Controls.Add(this.btnSalir);
			this.pnlTareas.Dock = System.Windows.Forms.DockStyle.Right;
			this.pnlTareas.Location = new System.Drawing.Point(800, 82);
			this.pnlTareas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pnlTareas.Name = "pnlTareas";
			this.pnlTareas.Size = new System.Drawing.Size(200, 453);
			this.pnlTareas.TabIndex = 1;
			// 
			// btnNuevo
			// 
			this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(93)))), ((int)(((byte)(142)))));
			this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnNuevo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnNuevo.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnNuevo.Location = new System.Drawing.Point(3, 2);
			this.btnNuevo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnNuevo.Name = "btnNuevo";
			this.btnNuevo.Size = new System.Drawing.Size(197, 54);
			this.btnNuevo.TabIndex = 0;
			this.btnNuevo.Text = "Nuevo";
			this.btnNuevo.UseVisualStyleBackColor = false;
			this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
			// 
			// btnActualizar
			// 
			this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(93)))), ((int)(((byte)(142)))));
			this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnActualizar.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnActualizar.Location = new System.Drawing.Point(3, 60);
			this.btnActualizar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.Size = new System.Drawing.Size(197, 54);
			this.btnActualizar.TabIndex = 1;
			this.btnActualizar.Text = "Actualizar";
			this.btnActualizar.UseVisualStyleBackColor = false;
			this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(93)))), ((int)(((byte)(142)))));
			this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEliminar.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnEliminar.Location = new System.Drawing.Point(3, 118);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(197, 54);
			this.btnEliminar.TabIndex = 2;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
			// 
			// btnSalir
			// 
			this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(93)))), ((int)(((byte)(142)))));
			this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSalir.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnSalir.Location = new System.Drawing.Point(3, 176);
			this.btnSalir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(197, 54);
			this.btnSalir.TabIndex = 6;
			this.btnSalir.Text = "Salir";
			this.btnSalir.UseVisualStyleBackColor = false;
			this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
			// 
			// pnlTrabajo
			// 
			this.pnlTrabajo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
			this.pnlTrabajo.Controls.Add(this.label2);
			this.pnlTrabajo.Controls.Add(this.txtNombre);
			this.pnlTrabajo.Controls.Add(this.label3);
			this.pnlTrabajo.Controls.Add(this.txtNroMovil);
			this.pnlTrabajo.Controls.Add(this.label4);
			this.pnlTrabajo.Controls.Add(this.txtCorreo);
			this.pnlTrabajo.Controls.Add(this.label5);
			this.pnlTrabajo.Controls.Add(this.dtFechaNac);
			this.pnlTrabajo.Controls.Add(this.label6);
			this.pnlTrabajo.Controls.Add(this.cbxCargo);
			this.pnlTrabajo.Controls.Add(this.btnCancelar);
			this.pnlTrabajo.Controls.Add(this.btnGuardar);
			this.pnlTrabajo.Controls.Add(this.dtListado);
			this.pnlTrabajo.Controls.Add(this.label7);
			this.pnlTrabajo.Controls.Add(this.txtBuscar);
			this.pnlTrabajo.Controls.Add(this.btnBuscar);
			this.pnlTrabajo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlTrabajo.Location = new System.Drawing.Point(0, 82);
			this.pnlTrabajo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pnlTrabajo.Name = "pnlTrabajo";
			this.pnlTrabajo.Size = new System.Drawing.Size(800, 453);
			this.pnlTrabajo.TabIndex = 2;
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(3, 5);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(101, 20);
			this.label2.TabIndex = 0;
			this.label2.Text = "Nombre (*)";
			// 
			// txtNombre
			// 
			this.txtNombre.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtNombre.Enabled = false;
			this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNombre.Location = new System.Drawing.Point(110, 2);
			this.txtNombre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(671, 27);
			this.txtNombre.TabIndex = 1;
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(3, 36);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(124, 20);
			this.label3.TabIndex = 2;
			this.label3.Text = "Numero Movil";
			// 
			// txtNroMovil
			// 
			this.txtNroMovil.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtNroMovil.Enabled = false;
			this.txtNroMovil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNroMovil.Location = new System.Drawing.Point(133, 33);
			this.txtNroMovil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtNroMovil.Name = "txtNroMovil";
			this.txtNroMovil.Size = new System.Drawing.Size(239, 27);
			this.txtNroMovil.TabIndex = 3;
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(378, 36);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(66, 20);
			this.label4.TabIndex = 4;
			this.label4.Text = "Correo";
			// 
			// txtCorreo
			// 
			this.txtCorreo.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtCorreo.Enabled = false;
			this.txtCorreo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtCorreo.Location = new System.Drawing.Point(450, 33);
			this.txtCorreo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtCorreo.Name = "txtCorreo";
			this.txtCorreo.Size = new System.Drawing.Size(319, 27);
			this.txtCorreo.TabIndex = 5;
			// 
			// label5
			// 
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(3, 68);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(110, 20);
			this.label5.TabIndex = 6;
			this.label5.Text = "Fecha Nac. ";
			// 
			// dtFechaNac
			// 
			this.dtFechaNac.Enabled = false;
			this.dtFechaNac.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtFechaNac.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtFechaNac.Location = new System.Drawing.Point(119, 64);
			this.dtFechaNac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dtFechaNac.Name = "dtFechaNac";
			this.dtFechaNac.Size = new System.Drawing.Size(252, 27);
			this.dtFechaNac.TabIndex = 7;
			// 
			// label6
			// 
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(377, 68);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(86, 20);
			this.label6.TabIndex = 8;
			this.label6.Text = "Cargo (*)";
			// 
			// cbxCargo
			// 
			this.cbxCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbxCargo.Enabled = false;
			this.cbxCargo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbxCargo.FormattingEnabled = true;
			this.cbxCargo.Location = new System.Drawing.Point(469, 64);
			this.cbxCargo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.cbxCargo.Name = "cbxCargo";
			this.cbxCargo.Size = new System.Drawing.Size(295, 28);
			this.cbxCargo.TabIndex = 9;
			// 
			// btnCancelar
			// 
			this.btnCancelar.BackColor = System.Drawing.Color.Red;
			this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCancelar.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnCancelar.Location = new System.Drawing.Point(3, 96);
			this.btnCancelar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnCancelar.Name = "btnCancelar";
			this.btnCancelar.Size = new System.Drawing.Size(385, 55);
			this.btnCancelar.TabIndex = 15;
			this.btnCancelar.Text = "Cancelar";
			this.btnCancelar.UseVisualStyleBackColor = false;
			this.btnCancelar.Visible = false;
			this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
			// 
			// btnGuardar
			// 
			this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
			this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGuardar.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.btnGuardar.Location = new System.Drawing.Point(394, 96);
			this.btnGuardar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(403, 55);
			this.btnGuardar.TabIndex = 14;
			this.btnGuardar.Text = "Guardar";
			this.btnGuardar.UseVisualStyleBackColor = false;
			this.btnGuardar.Visible = false;
			this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
			// 
			// dtListado
			// 
			this.dtListado.AllowUserToAddRows = false;
			this.dtListado.AllowUserToDeleteRows = false;
			this.dtListado.AllowUserToOrderColumns = true;
			this.dtListado.ColumnHeadersHeight = 35;
			this.dtListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dtListado.Location = new System.Drawing.Point(3, 155);
			this.dtListado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dtListado.Name = "dtListado";
			this.dtListado.ReadOnly = true;
			this.dtListado.RowHeadersWidth = 51;
			this.dtListado.RowTemplate.Height = 24;
			this.dtListado.Size = new System.Drawing.Size(791, 218);
			this.dtListado.TabIndex = 10;
			this.dtListado.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtListado_CellEnter);
			// 
			// label7
			// 
			this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.Location = new System.Drawing.Point(3, 388);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(69, 20);
			this.label7.TabIndex = 11;
			this.label7.Text = "Buscar";
			// 
			// txtBuscar
			// 
			this.txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtBuscar.Location = new System.Drawing.Point(78, 384);
			this.txtBuscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtBuscar.Name = "txtBuscar";
			this.txtBuscar.Size = new System.Drawing.Size(560, 27);
			this.txtBuscar.TabIndex = 12;
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(243)))));
			this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBuscar.Location = new System.Drawing.Point(644, 377);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(141, 42);
			this.btnBuscar.TabIndex = 13;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = false;
			this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
			// 
			// FrmContactos
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 535);
			this.Controls.Add(this.pnlTrabajo);
			this.Controls.Add(this.pnlTareas);
			this.Controls.Add(this.pnlTitulo);
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "FrmContactos";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Load += new System.EventHandler(this.FrmContactos_Load);
			this.pnlTitulo.ResumeLayout(false);
			this.pnlTitulo.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.pnlTareas.ResumeLayout(false);
			this.pnlTrabajo.ResumeLayout(false);
			this.pnlTrabajo.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dtListado)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlTitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.FlowLayoutPanel pnlTareas;
        private System.Windows.Forms.FlowLayoutPanel pnlTrabajo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNroMovil;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtFechaNac;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbxCargo;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.DataGridView dtListado;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
    }
}