using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_entidad;
using Capa_negocio;

namespace Capa_presentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            N_edificio objEdificio = new N_edificio();

            string codigo = Txtcodigo.Text;
            string contraseña = Txtcontraseña.Text;

            var ob = objEdificio.Lista_Administrador();

            bool codigoEncontrado = false;
            bool contraseñaValida = false;

            foreach (var administrador in ob)
            {
                if (codigo == administrador.Codigo1)
                {
                    codigoEncontrado = true;

                    if (contraseña == administrador.Contraseña1)
                    {
                        contraseñaValida = true;
                        break;
                    }
                }
            }

            if (codigoEncontrado)
            {
                if (contraseñaValida)
                {
                    MessageBox.Show("Usuario válido");
                    this.Close();
                    Nuevo_usuario ver = new Nuevo_usuario();
                    ver.Show();
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta");
                }
            }
            else
            {
                MessageBox.Show("Código no encontrado");
            }
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            this.Hide();
            Inicio ver = new Inicio();
            ver.Show();
        }
    }
}
