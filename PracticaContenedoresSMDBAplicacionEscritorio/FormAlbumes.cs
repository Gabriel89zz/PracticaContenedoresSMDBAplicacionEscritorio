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
    public partial class FormAlbumes : Form
    {
        private int _idSeleccionado = 0;
        public FormAlbumes()
        {
            InitializeComponent();
        }

        private void cmbBanda_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormAlbumes_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Álbumes - Conectado a: " + Form1.MotorSeleccionado;
            CargarBandas(); // Llenamos el ComboBox primero
            CargarDatos();
        }

        private void CargarBandas()
        {
            string query = "SELECT Id, Nombre FROM Bandas WHERE Status = 1";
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

                cmbBanda.DataSource = tabla;
                cmbBanda.DisplayMember = "Nombre";
                cmbBanda.ValueMember = "Id";
                cmbBanda.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las bandas: " + ex.Message);
            }
        }

        private void CargarDatos()
        {
            // JOIN para mostrar el Nombre de la Banda en la tabla
            string query = @"
                SELECT a.Id, a.Titulo, a.Anio, a.BandaId, b.Nombre AS Banda 
                FROM Albumes a
                LEFT JOIN Bandas b ON a.BandaId = b.Id
                WHERE a.Status = 1";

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

                dgvAlbumes.DataSource = tabla;

                // Ocultamos la columna numérica para que el usuario solo vea el texto
                if (dgvAlbumes.Columns["BandaId"] != null)
                {
                    dgvAlbumes.Columns["BandaId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAnio.Text) || cmbBanda.SelectedValue == null)
            {
                MessageBox.Show("Llena el título, el año y selecciona una banda, bro.");
                return;
            }

            // Validamos que el año sea un número
            if (!int.TryParse(txtAnio.Text, out int anioParsed))
            {
                MessageBox.Show("El año debe ser un número válido.");
                return;
            }

            string query = "INSERT INTO Albumes (Titulo, Anio, BandaId, Status, CreatedAt, CreatedBy) " +
                           "VALUES (@Titulo, @Anio, @BandaId, 1, @Fecha, 1)";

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
                            cmd.Parameters.AddWithValue("@Anio", anioParsed);
                            cmd.Parameters.AddWithValue("@BandaId", Convert.ToInt32(cmbBanda.SelectedValue));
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
                            cmd.Parameters.AddWithValue("@Anio", anioParsed);
                            cmd.Parameters.AddWithValue("@BandaId", Convert.ToInt32(cmbBanda.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Álbum guardado exitosamente.");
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
                MessageBox.Show("Selecciona un álbum de la tabla primero.");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anioParsed))
            {
                MessageBox.Show("El año debe ser un número válido.");
                return;
            }

            string query = "UPDATE Albumes SET Titulo = @Titulo, Anio = @Anio, BandaId = @BandaId, " +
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
                            cmd.Parameters.AddWithValue("@Anio", anioParsed);
                            cmd.Parameters.AddWithValue("@BandaId", Convert.ToInt32(cmbBanda.SelectedValue));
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
                            cmd.Parameters.AddWithValue("@Anio", anioParsed);
                            cmd.Parameters.AddWithValue("@BandaId", Convert.ToInt32(cmbBanda.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Álbum actualizado.");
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

            if (MessageBox.Show("¿Seguro que quieres borrar este álbum?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "UPDATE Albumes SET Status = 0, DeletedAt = @Fecha, DeletedBy = 1 WHERE Id = @Id";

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

                    MessageBox.Show("Álbum eliminado lógicamente.");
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
            txtAnio.Clear();
            cmbBanda.SelectedIndex = -1;
            _idSeleccionado = 0;
            dgvAlbumes.ClearSelection();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvAlbumes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAlbumes.CurrentRow != null)
            {
                _idSeleccionado = Convert.ToInt32(dgvAlbumes.CurrentRow.Cells["Id"].Value);
                txtTitulo.Text = dgvAlbumes.CurrentRow.Cells["Titulo"].Value?.ToString();
                txtAnio.Text = dgvAlbumes.CurrentRow.Cells["Anio"].Value?.ToString();

                // Asignamos el valor al ComboBox validando que no sea nulo
                if (dgvAlbumes.CurrentRow.Cells["BandaId"].Value != DBNull.Value)
                {
                    cmbBanda.SelectedValue = Convert.ToInt32(dgvAlbumes.CurrentRow.Cells["BandaId"].Value);
                }
            }
        }
    }
}
