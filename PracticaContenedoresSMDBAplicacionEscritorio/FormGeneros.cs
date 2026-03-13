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
    public partial class FormGeneros : Form
    {
        private int _idSeleccionado = 0;
        public FormGeneros()
        {
            InitializeComponent();
        }

        private void FormGeneros_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Géneros - Conectado a: " + Form1.MotorSeleccionado;
            CargarDatos();
        }

        private void CargarDatos()
        {
            // Solo traemos el Id y el Nombre de los géneros activos
            string query = "SELECT Id, Nombre FROM Generos WHERE Status = 1";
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

                dgvGeneros.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe el nombre del género, bro.");
                return;
            }

            string query = "INSERT INTO Generos (Nombre, Status, CreatedAt, CreatedBy) VALUES (@Nombre, 1, @Fecha, 1)";

            try
            {
                if (Form1.MotorSeleccionado == "SQL")
                {
                    using (SqlConnection conexion = new SqlConnection(ConfiguracionBD.CadenaSQL))
                    {
                        conexion.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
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
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Género guardado exitosamente.");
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
                MessageBox.Show("Selecciona un género de la tabla primero.");
                return;
            }

            string query = "UPDATE Generos SET Nombre = @Nombre, EditedAt = @Fecha, EditedBy = 1 WHERE Id = @Id";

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
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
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
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Género actualizado.");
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

            if (MessageBox.Show("¿Seguro que quieres borrar este género?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "UPDATE Generos SET Status = 0, DeletedAt = @Fecha, DeletedBy = 1 WHERE Id = @Id";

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

                    MessageBox.Show("Género eliminado lógicamente.");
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
            txtNombre.Clear();
            _idSeleccionado = 0;
            dgvGeneros.ClearSelection();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvGeneros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvGeneros.CurrentRow != null)
            {
                _idSeleccionado = Convert.ToInt32(dgvGeneros.CurrentRow.Cells["Id"].Value);
                txtNombre.Text = dgvGeneros.CurrentRow.Cells["Nombre"].Value?.ToString();
            }
        }
    }
}
