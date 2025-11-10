using _02_CRUD.Vistas.Dashboard;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace O2_CRUD.Vistas
{
    public partial class frm_login : Form
    {
        int intentos = 0;
        SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-4BT9EAP\\SQLEXPRESS;Initial Catalog=cuarto25m26;Integrated Security=True");

        public frm_login()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            try
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Contraseña=@contraseña", conexion);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);

                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                {
                    MessageBox.Show("Bienvenido " + usuario, "Acceso concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm_dashboard dash = new frm_dashboard();
                    dash.Show();
                    this.Hide();
                }
                else
                {
                    intentos++;
                    MessageBox.Show("Usuario o contraseña incorrectos. Intento " + intentos + " de 3", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (intentos >= 3)
                    {
                        MessageBox.Show("Has superado el número máximo de intentos. El sistema se cerrará.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }
    }

