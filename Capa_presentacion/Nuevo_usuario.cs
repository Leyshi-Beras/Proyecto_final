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
    public partial class Nuevo_usuario : Form
    {
        string nombre;
        string apellido;
        string contraseña;
        string tipousuario;
        string carrera;
        string fecha_nacimiento;

        public Nuevo_usuario()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Nuevo_usuario_Load(object sender, EventArgs e)
        {

        }

        private void bunifuDatepicker1_onValueChanged(object sender, EventArgs e)
        {

        }

        private void agregar_admin()
        {
            DateTime fecha = DtFecha.Value;
            nombre = TxtNombre.Text;
            apellido = TxtApellido.Text;
            fecha_nacimiento = fecha.ToShortDateString();
            contraseña = TxtContraseña.Text;
            N_edificio objedificio = new N_edificio();


            E_edificio administrador = new E_edificio
            {
                Nombre1 = nombre,
                Apellido1 = apellido,
                Contraseña1 = contraseña,
                Fecha_nacimiento1 = fecha_nacimiento
            };

            try
            {
                objedificio.Isert_Admin(administrador);
                MessageBox.Show("Administrador agregado exitosamente.");
            } 
            catch(Exception e) 
            {
                MessageBox.Show($"Ocurrió un error: {e.Message}");
            }
        }

        private void agregar_estudiante()
        {
            nombre = TxtNombre.Text;
            apellido = TxtApellido.Text;
            carrera = CbCarrera.Text;
            fecha_nacimiento = DtFecha.ToString();

            N_edificio objedificio = new N_edificio();


            E_edificio Estudiante = new E_edificio
            {
                Nombre_est1 = nombre,
                Apellido_est1 = apellido,
                Carrera1 = carrera,
                Fecha_nacimiento_est1 = fecha_nacimiento
            };

            try
            {
                objedificio.Isert_Estudiante(Estudiante);
                MessageBox.Show("Estudiante agregado exitosamente.");
            }
            catch (Exception e)
            {
                MessageBox.Show($"Ocurrió un error: {e.Message}");
            }
        }
    
        private void TipoUsuario()
        {
            tipousuario = CbUsuario.Text;

            if(tipousuario == "Administrador")
            {
                agregar_admin();
            }
            else if (tipousuario == "Estudiante") { agregar_estudiante(); }
            else { MessageBox.Show("Seleccione un tipo de usuario."); }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            TipoUsuario();
        }

        private void BtnGuardar_Click_1(object sender, EventArgs e)
        {
            TipoUsuario();
        }

        private void BtnAtras_Click(object sender, EventArgs e)
        {
            this.Hide();
            Inicio ver = new Inicio();
            ver.Show();
        }

        private void BtnDatos_Click(object sender, EventArgs e)
        {
            this.Hide();
            Datos ver = new Datos();
            ver.Show();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Actualizar ver = new Actualizar();
            ver.Show();
        }
    }
}
