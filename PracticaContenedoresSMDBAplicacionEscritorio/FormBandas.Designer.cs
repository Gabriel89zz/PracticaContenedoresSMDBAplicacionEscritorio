namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    partial class FormBandas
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
            dgvBandas = new DataGridView();
            label1 = new Label();
            txtNombre = new TextBox();
            txtPais = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            cmbGenero = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvBandas).BeginInit();
            SuspendLayout();
            // 
            // dgvBandas
            // 
            dgvBandas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBandas.Location = new Point(159, 63);
            dgvBandas.Name = "dgvBandas";
            dgvBandas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBandas.Size = new Size(485, 235);
            dgvBandas.TabIndex = 0;
            dgvBandas.CellClick += dgvBandas_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(99, 332);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 1;
            label1.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(173, 334);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(364, 334);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(314, 332);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 3;
            label2.Text = "Pais:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(511, 331);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 5;
            label3.Text = "Genero:";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(151, 382);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 36);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(285, 382);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(92, 36);
            btnEditar.TabIndex = 8;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(417, 382);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(542, 382);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 36);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // cmbGenero
            // 
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(587, 335);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(121, 23);
            cmbGenero.TabIndex = 11;
            // 
            // FormBandas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbGenero);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(label3);
            Controls.Add(txtPais);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(dgvBandas);
            Name = "FormBandas";
            Text = "FormBandas";
            Load += FormBandas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBandas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvBandas;
        private Label label1;
        private TextBox txtNombre;
        private TextBox txtPais;
        private Label label2;
        private Label label3;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private ComboBox cmbGenero;
    }
}