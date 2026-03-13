using Microsoft.Data.SqlClient;
using MySqlConnector;
using System.Data;

namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    public partial class FormBandas : Form
    {
        private int _idSeleccionado = 0;
        public FormBandas()
        {
            InitializeComponent();
        }

        private void FormBandas_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Bandas - Conectado a: " + Form1.MotorSeleccionado;
            CargarGeneros();
            CargarDatos();
        }

        private void CargarDatos()
        {
            // Hacemos un LEFT JOIN para cruzar las tablas y traer el nombre del género.
            // Ojo: Traemos 'b.GeneroId' (para el programa) y 'g.Nombre AS Genero' (para la vista).
            string query = @"
        SELECT b.Id, b.Nombre, b.PaisOrigen, b.GeneroId, g.Nombre AS Genero 
        FROM Bandas b
        LEFT JOIN Generos g ON b.GeneroId = g.Id
        WHERE b.Status = 1";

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

                // Asignamos la tabla al DataGridView
                dgvBandas.DataSource = tabla;

                // EL TRUCO VISUAL: Ocultamos la columna 'GeneroId' para que el usuario 
                // solo vea la columna 'Genero' (el nombre).
                if (dgvBandas.Columns["GeneroId"] != null)
                {
                    dgvBandas.Columns["GeneroId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }


        private void CargarGeneros()
        {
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

                // El truco maestro del ComboBox:
                cmbGenero.DataSource = tabla;
                cmbGenero.DisplayMember = "Nombre"; // Lo que el usuario lee
                cmbGenero.ValueMember = "Id";       // El número oculto que tú vas a guardar
                cmbGenero.SelectedIndex = -1;       // Para que empiece vacío sin nada seleccionado
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los géneros: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || cmbGenero.SelectedValue == null)
            {
                MessageBox.Show("Mínimo escribe el Nombre y selecciona el Género.");
                return;
            }

            string query = "INSERT INTO Bandas (Nombre, PaisOrigen, GeneroId, Status, CreatedAt, CreatedBy) " +
                           "VALUES (@Nombre, @Pais, @GeneroId, 1, @Fecha, 1)";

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
                            cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                            cmd.Parameters.AddWithValue("@GeneroId", Convert.ToInt32(cmbGenero.SelectedValue));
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
                            cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                            cmd.Parameters.AddWithValue("@GeneroId", Convert.ToInt32(cmbGenero.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Banda agregada exitosamente.");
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
                MessageBox.Show("Selecciona una banda de la tabla primero.");
                return;
            }

            string query = "UPDATE Bandas SET Nombre = @Nombre, PaisOrigen = @Pais, GeneroId = @GeneroId, " +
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
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                            cmd.Parameters.AddWithValue("@GeneroId", Convert.ToInt32(cmbGenero.SelectedValue));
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
                            cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                            cmd.Parameters.AddWithValue("@GeneroId", Convert.ToInt32(cmbGenero.SelectedValue));
                            cmd.Parameters.AddWithValue("@Fecha", DateTime.UtcNow);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Banda actualizada.");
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

            if (MessageBox.Show("¿Seguro que quieres borrar esta banda?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string query = "UPDATE Bandas SET Status = 0, DeletedAt = @Fecha, DeletedBy = 1 WHERE Id = @Id";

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

                    MessageBox.Show("Banda eliminada lógicamente.");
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
            txtPais.Clear();
            cmbGenero.SelectedIndex = -1;
            _idSeleccionado = 0;
            dgvBandas.ClearSelection();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvBandas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBandas.CurrentRow != null)
            {
                _idSeleccionado = Convert.ToInt32(dgvBandas.CurrentRow.Cells["Id"].Value);
                txtNombre.Text = dgvBandas.CurrentRow.Cells["Nombre"].Value?.ToString();
                txtPais.Text = dgvBandas.CurrentRow.Cells["PaisOrigen"].Value?.ToString();
                cmbGenero.SelectedValue = Convert.ToInt32(dgvBandas.CurrentRow.Cells["GeneroId"].Value);
            }
        }
    }
}
