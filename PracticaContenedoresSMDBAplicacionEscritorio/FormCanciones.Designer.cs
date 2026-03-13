namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    partial class FormCanciones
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
            label3 = new Label();
            cmbAlbum = new ComboBox();
            txtDuracion = new TextBox();
            label2 = new Label();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            txtTitulo = new TextBox();
            dgvCanciones = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCanciones).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(553, 333);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 42;
            label3.Text = "Album:";
            // 
            // cmbAlbum
            // 
            cmbAlbum.FormattingEnabled = true;
            cmbAlbum.Location = new Point(618, 334);
            cmbAlbum.Name = "cmbAlbum";
            cmbAlbum.Size = new Size(121, 23);
            cmbAlbum.TabIndex = 41;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(399, 334);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(100, 23);
            txtDuracion.TabIndex = 40;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(249, 332);
            label2.Name = "label2";
            label2.Size = new Size(144, 25);
            label2.TabIndex = 39;
            label2.Text = "Duración (ej. 4:03):";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(527, 385);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 36);
            btnLimpiar.TabIndex = 38;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(402, 385);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 37;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(270, 385);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(92, 36);
            btnEditar.TabIndex = 36;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(136, 385);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 36);
            btnGuardar.TabIndex = 35;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(114, 333);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 34;
            // 
            // dgvCanciones
            // 
            dgvCanciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCanciones.Location = new Point(156, 51);
            dgvCanciones.Name = "dgvCanciones";
            dgvCanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCanciones.Size = new Size(485, 235);
            dgvCanciones.TabIndex = 33;
            dgvCanciones.CellClick += dgvCanciones_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 332);
            label1.Name = "label1";
            label1.Size = new Size(55, 25);
            label1.TabIndex = 43;
            label1.Text = "Titulo:";
            // 
            // FormCanciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(cmbAlbum);
            Controls.Add(txtDuracion);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTitulo);
            Controls.Add(dgvCanciones);
            Name = "FormCanciones";
            Text = "FormCanciones";
            Load += FormCanciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCanciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private ComboBox cmbAlbum;
        private TextBox txtDuracion;
        private Label label2;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private TextBox txtTitulo;
        private DataGridView dgvCanciones;
        private Label label1;
    }
}