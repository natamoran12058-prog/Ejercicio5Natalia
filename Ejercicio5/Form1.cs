using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Ejercicio5
{
    public partial class Form1 : Form
    {
        OleDbConnection conBD = new OleDbConnection();
        string sAccion = "";

        public Form1()
        {
            InitializeComponent();
        }

        public void abrirConexion()
        {
            try
            {
                if (conBD.State != ConnectionState.Open)
                {
                    conBD.ConnectionString =
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\Desktop\EjercicioRectangulos\Ejercicio5\Rectangulos.accdb";

                    conBD.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        public void cerrarConexion()
        {
            if (conBD.State == ConnectionState.Open)
            {
                conBD.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            abrirConexion();
            activarAcciones();
        }

        private void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            butModificacion.Enabled = true;

            butAceptar.Enabled = false;
            butCancelar.Enabled = false;

            sAccion = "";
        }

        private void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            butModificacion.Enabled = false;

            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            desactivarAcciones();
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";
            desactivarAcciones();
        }

        private void butBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";
            desactivarAcciones();
        }

        private void butModificacion_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";
            desactivarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            cerrarConexion();
            this.Close();
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            abrirConexion();

            try
            {
                if (sAccion == "Consulta")
                {
                    string sql = "SELECT * FROM Rectangulos WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    OleDbDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtBase.Text = dr["Base"].ToString();
                        txtAltura.Text = dr["Altura"].ToString();
                        txtPerimetro.Text = dr["Perimetro"].ToString();
                        txtSuperficie.Text = dr["Superficie"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Registro no encontrado");
                    }
                }

                if (sAccion == "Alta")
                {
                    double baseR = Convert.ToDouble(txtBase.Text);
                    double altura = Convert.ToDouble(txtAltura.Text);

                    double perimetro = 2 * (baseR + altura);
                    double superficie = baseR * altura;

                    txtPerimetro.Text = perimetro.ToString("0.00");
                    txtSuperficie.Text = superficie.ToString("0.00");

                    string sql = "INSERT INTO Rectangulos (Base, Altura, Perimetro, Superficie) VALUES (?,?,?,?)";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Base", baseR);
                    cmd.Parameters.AddWithValue("@Altura", altura);
                    cmd.Parameters.AddWithValue("@Perimetro", perimetro);
                    cmd.Parameters.AddWithValue("@Superficie", superficie);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Rectángulo guardado");
                }

                if (sAccion == "Modificacion")
                {
                    double baseR = Convert.ToDouble(txtBase.Text);
                    double altura = Convert.ToDouble(txtAltura.Text);

                    double perimetro = 2 * (baseR + altura);
                    double superficie = baseR * altura;

                    txtPerimetro.Text = perimetro.ToString("0.00");
                    txtSuperficie.Text = superficie.ToString("0.00");

                    string sql = "UPDATE Rectangulos SET Base=?, Altura=?, Perimetro=?, Superficie=? WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Base", baseR);
                    cmd.Parameters.AddWithValue("@Altura", altura);
                    cmd.Parameters.AddWithValue("@Perimetro", perimetro);
                    cmd.Parameters.AddWithValue("@Superficie", superficie);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro modificado");
                }

                if (sAccion == "Baja")
                {
                    string sql = "DELETE FROM Rectangulos WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Rectángulo eliminado");
                }

                activarAcciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}