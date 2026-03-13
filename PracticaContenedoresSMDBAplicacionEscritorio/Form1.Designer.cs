namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            rbSqlServer = new RadioButton();
            rbMariaDB = new RadioButton();
            btnBandas = new Button();
            groupBox1 = new GroupBox();
            btnGeneros = new Button();
            btnCanciones = new Button();
            btnAlbumes = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Google Sans Flex ExtraBold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(201, 32);
            label1.Name = "label1";
            label1.Size = new Size(370, 36);
            label1.TabIndex = 0;
            label1.Text = "PRACTICA CONTENEDORES SMDB";
            // 
            // rbSqlServer
            // 
            rbSqlServer.AutoSize = true;
            rbSqlServer.Checked = true;
            rbSqlServer.Location = new Point(15, 31);
            rbSqlServer.Name = "rbSqlServer";
            rbSqlServer.Size = new Size(113, 29);
            rbSqlServer.TabIndex = 1;
            rbSqlServer.TabStop = true;
            rbSqlServer.Text = "SQL SERVER";
            rbSqlServer.UseVisualStyleBackColor = true;
            rbSqlServer.CheckedChanged += rbSqlServer_CheckedChanged;
            // 
            // rbMariaDB
            // 
            rbMariaDB.AutoSize = true;
            rbMariaDB.Location = new Point(15, 56);
            rbMariaDB.Name = "rbMariaDB";
            rbMariaDB.Size = new Size(89, 29);
            rbMariaDB.TabIndex = 2;
            rbMariaDB.TabStop = true;
            rbMariaDB.Text = "MariaDB";
            rbMariaDB.UseVisualStyleBackColor = true;
            rbMariaDB.CheckedChanged += rbMariaDB_CheckedChanged;
            // 
            // btnBandas
            // 
            btnBandas.Font = new Font("Google Sans Flex", 12F, FontStyle.Bold);
            btnBandas.Location = new Point(426, 221);
            btnBandas.Name = "btnBandas";
            btnBandas.Size = new Size(120, 55);
            btnBandas.TabIndex = 3;
            btnBandas.Text = "Bandas";
            btnBandas.UseVisualStyleBackColor = true;
            btnBandas.Click += btnBandas_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbMariaDB);
            groupBox1.Controls.Add(rbSqlServer);
            groupBox1.Font = new Font("Google Sans Flex Medium", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(282, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(214, 102);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seleccionar Base de Datos";
            // 
            // btnGeneros
            // 
            btnGeneros.Font = new Font("Google Sans Flex", 12F, FontStyle.Bold);
            btnGeneros.Location = new Point(239, 221);
            btnGeneros.Name = "btnGeneros";
            btnGeneros.Size = new Size(120, 55);
            btnGeneros.TabIndex = 5;
            btnGeneros.Text = "Generos";
            btnGeneros.UseVisualStyleBackColor = true;
            btnGeneros.Click += btnGeneros_Click;
            // 
            // btnCanciones
            // 
            btnCanciones.Font = new Font("Google Sans Flex", 12F, FontStyle.Bold);
            btnCanciones.Location = new Point(426, 314);
            btnCanciones.Name = "btnCanciones";
            btnCanciones.Size = new Size(120, 55);
            btnCanciones.TabIndex = 6;
            btnCanciones.Text = "Canciones";
            btnCanciones.UseVisualStyleBackColor = true;
            btnCanciones.Click += btnCanciones_Click;
            // 
            // btnAlbumes
            // 
            btnAlbumes.Font = new Font("Google Sans Flex", 12F, FontStyle.Bold);
            btnAlbumes.Location = new Point(239, 314);
            btnAlbumes.Name = "btnAlbumes";
            btnAlbumes.Size = new Size(120, 55);
            btnAlbumes.TabIndex = 7;
            btnAlbumes.Text = "Albumes";
            btnAlbumes.UseVisualStyleBackColor = true;
            btnAlbumes.Click += btnAlbumes_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 462);
            Controls.Add(btnAlbumes);
            Controls.Add(btnCanciones);
            Controls.Add(btnGeneros);
            Controls.Add(groupBox1);
            Controls.Add(btnBandas);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rbSqlServer;
        private RadioButton rbMariaDB;
        private Button btnBandas;
        private GroupBox groupBox1;
        private Button btnGeneros;
        private Button btnCanciones;
        private Button btnAlbumes;
    }
}
