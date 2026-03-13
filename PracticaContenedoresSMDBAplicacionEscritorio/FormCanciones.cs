using Microsoft.Data.SqlClient;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    public partial class FormCanciones : Form
    {
        private int _idSeleccionado = 0;
        public FormCanciones()
        {
            InitializeComponent();
        }

        private void FormCanciones_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Canciones - Conectado a: " + Form1.MotorSeleccionado;
            CargarAlbumes(); 
            CargarDatos();
        }

        private void CargarAlbumes()
        {
            string query = "SELECT Id, Titulo FROM Albumes WHERE Status = 1";
            DataTable tabla = new DataTable();

            try
            {
                if (Form1.MotorSeleccionado == "SQL")
                {
                    using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                            {
                                adapter.Fill(tabla);
                            }
                        }
                    }
                }
                else
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConfiguracionBD.CadenaMariaDB))
                    {
                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            {
                                adapter.Fill(tabla);
                            }
                        }
                    }
                }

                cmbAlbum.DataSource = tabla;
                cmbAlbum.DisplayMember = "Titulo";
                cmbAlbum.ValueMember = "Id";
                cmbAlbum.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los álbumes: " + ex.Message);
            }
        }

        private void CargarDatos()
        {
            // JOIN para mostrar el Título del Álbum en la tabla de canciones
            string query = @"
                SELECT c.Id, c.Titulo, c.Duracion, c.AlbumId, a.Titulo AS Album 
                FROM Canciones c
                LEFT JOIN Albumes a ON c.AlbumId = a.Id
                WHERE c.Status = 1";

            DataTable tabla = new DataTable();

            try
            {
                if (Form1.MotorSeleccionado == "SQL")
                {
                    using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                            {
                                adapter.Fill(tabla);
                            }
                        }
                    }
                }
                else // MARIA
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConfiguracionBD.CadenaMariaDB))
                    {
                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            {
                                adapter.Fill(tabla);
                            }
                        }
                    }
                }

                dgvCanciones.DataSource = tabla;

                // Ocultamos la columna numérica del AlbumId
                if (dgvCanciones.Columns["AlbumId"] != null)
                {
                    dgvCanciones.Columns["AlbumId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtDuracion.Text) || cmbAlbum.SelectedValue == null)
            {
                MessageBox.Show("Llena el título, la duración y selecciona un álbum, bro.");
                return;
            }

            string query = "INSERT INTO Canciones (Titulo, Duracion, AlbumId, Status, CreatedAt, CreatedBy) " +
                           "VALUES (@Titulo, @Duracion, @AlbumId, 1, @Fecha, 1)";

            try
            {
                if (Form1.MotorSeleccionado == "SQL")
                {
                    using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                    {
                        conexion.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);
                            cmd.Parameters.AddWithValue("@AlbumId", Convert.ToInt32(cmbAlbum.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConfiguracionBD.CadenaMariaDB))
                    {
                        conexion.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);
                            cmd.Parameters.AddWithValue("@AlbumId", Convert.ToInt32(cmbAlbum.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Canción guardada exitosamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona una canción de la tabla primero.");
                return;
            }

            string query = "UPDATE Canciones SET Titulo = @Titulo, Duracion = @Duracion, AlbumId = @AlbumId, " +
                           "EditedAt = @Fecha, EditedBy = 1 WHERE Id = @Id";

            try
            {
                if (Form1.MotorSeleccionado == "SQL")
                {
                    using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                    {
                        conexion.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Id", _idSeleccionado);
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);
                            cmd.Parameters.AddWithValue("@AlbumId", Convert.ToInt32(cmbAlbum.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    using (MySqlConnection conexion = new MySqlConnection(ConfiguracionBD.CadenaMariaDB))
                    {
                        conexion.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Id", _idSeleccionado);
                            cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                            cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);
                            cmd.Parameters.AddWithValue("@AlbumId", Convert.ToInt32(cmbAlbum.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Canción actualizada.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0) return;

            if (MessageBox.Show("¿Seguro que quieres borrar esta canción?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "UPDATE Canciones SET Status = 0, DeletedAt = @Fecha, DeletedBy = 1 WHERE Id = @Id";

                try
                {
                    if (Form1.MotorSeleccionado == "SQL")
                    {
                        using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                        {
                            conexion.Open();
                            using (SqlCommand cmd = new SqlCommand(query, conexion))
                            {
                                cmd.Parameters.AddWithValue("@Id", _idSeleccionado);
                                cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        using (MySqlConnection conexion = new MySqlConnection(ConfiguracionBD.CadenaMariaDB))
                        {
                            conexion.Open();
                            using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                            {
                                cmd.Parameters.AddWithValue("@Id", _idSeleccionado);
                                cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    MessageBox.Show("Canción eliminada lógicamente.");
                    LimpiarCampos();
                    CargarDatos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtDuracion.Clear();
            cmbAlbum.SelectedIndex = -1;
            _idSeleccionado = 0;
            dgvCanciones.ClearSelection();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvCanciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCanciones.CurrentRow != null)
            {
                _idSeleccionado = Convert.ToInt32(dgvCanciones.CurrentRow.Cells["Id"].Value);
                txtTitulo.Text = dgvCanciones.CurrentRow.Cells["Titulo"].Value?.ToString();
                txtDuracion.Text = dgvCanciones.CurrentRow.Cells["Duracion"].Value?.ToString();

                if (dgvCanciones.CurrentRow.Cells["AlbumId"].Value != DBNull.Value)
                {
                    cmbAlbum.SelectedValue = Convert.ToInt32(dgvCanciones.CurrentRow.Cells["AlbumId"].Value);
                }
            }
        }
    }
}
