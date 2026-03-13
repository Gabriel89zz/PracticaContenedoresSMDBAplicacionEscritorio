namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    partial class FormAlbumes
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
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            txtTitulo = new TextBox();
            label1 = new Label();
            dgvAlbumes = new DataGridView();
            txtAnio = new TextBox();
            label2 = new Label();
            cmbBanda = new ComboBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAlbumes).BeginInit();
            SuspendLayout();
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(546, 385);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 36);
            btnLimpiar.TabIndex = 28;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(421, 385);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 27;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(289, 385);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(92, 36);
            btnEditar.TabIndex = 26;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(155, 385);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 36);
            btnGuardar.TabIndex = 25;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(107, 326);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(51, 324);
            label1.Name = "label1";
            label1.Size = new Size(55, 25);
            label1.TabIndex = 23;
            label1.Text = "Titulo:";
            // 
            // dgvAlbumes
            // 
            dgvAlbumes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlbumes.Location = new Point(156, 44);
            dgvAlbumes.Name = "dgvAlbumes";
            dgvAlbumes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlbumes.Size = new Size(485, 235);
            dgvAlbumes.TabIndex = 22;
            dgvAlbumes.CellClick += dgvAlbumes_CellClick;
            // 
            // txtAnio
            // 
            txtAnio.Location = new Point(392, 327);
            txtAnio.Name = "txtAnio";
            txtAnio.Size = new Size(100, 23);
            txtAnio.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(230, 325);
            label2.Name = "label2";
            label2.Size = new Size(159, 25);
            label2.TabIndex = 29;
            label2.Text = "Año de Lanzamiento:";
            // 
            // cmbBanda
            // 
            cmbBanda.FormattingEnabled = true;
            cmbBanda.Location = new Point(611, 327);
            cmbBanda.Name = "cmbBanda";
            cmbBanda.Size = new Size(121, 23);
            cmbBanda.TabIndex = 31;
            cmbBanda.SelectedIndexChanged += cmbBanda_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(546, 326);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 32;
            label3.Text = "Banda:";
            // 
            // FormAlbumes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(cmbBanda);
            Controls.Add(txtAnio);
            Controls.Add(label2);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTitulo);
            Controls.Add(label1);
            Controls.Add(dgvAlbumes);
            Name = "FormAlbumes";
            Text = "FormAlbumes";
            Load += FormAlbumes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAlbumes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private TextBox txtTitulo;
        private Label label1;
        private DataGridView dgvAlbumes;
        private TextBox txtAnio;
        private Label label2;
        private ComboBox cmbBanda;
        private Label label3;
    }
}