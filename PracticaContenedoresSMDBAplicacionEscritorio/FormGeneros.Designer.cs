namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    partial class FormGeneros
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
            txtNombre = new TextBox();
            label1 = new Label();
            dgvGeneros = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvGeneros).BeginInit();
            SuspendLayout();
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(543, 380);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 36);
            btnLimpiar.TabIndex = 21;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(418, 380);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(286, 380);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(92, 36);
            btnEditar.TabIndex = 19;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Google Sans Flex", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(152, 380);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 36);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(221, 322);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(147, 320);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 13;
            label1.Text = "Nombre:";
            // 
            // dgvGeneros
            // 
            dgvGeneros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGeneros.Location = new Point(150, 46);
            dgvGeneros.Name = "dgvGeneros";
            dgvGeneros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGeneros.Size = new Size(485, 235);
            dgvGeneros.TabIndex = 12;
            dgvGeneros.CellClick += dgvGeneros_CellClick;
            // 
            // FormGeneros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(dgvGeneros);
            Name = "FormGeneros";
            Text = "FormGeneros";
            Load += FormGeneros_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGeneros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private TextBox txtNombre;
        private Label label1;
        private DataGridView dgvGeneros;
    }
}