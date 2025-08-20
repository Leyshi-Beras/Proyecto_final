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
    public partial class Inicio : Form
    {
        string nombre;
        string apellido, correo, motivo, edificio, carrera, fecha_entrada, fecha_salida, aula;
        N_edificio objedificio = new N_edificio();
        public Inicio()
        {
            InitializeComponent();
        }

        N_edificio objEdificio = new N_edificio();

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Inicio_Load(object sender, EventArgs e)
        {

        }

        private void Insertar()
        {
            DateTime entrada = DtEntrada.Value;
            DateTime salida = DtSalida.Value;
            nombre = TxtNombre.Text;
            apellido = TxtApellido.Text;
            correo = TxtCorreo.Text;
            fecha_entrada = entrada.ToLongDateString();
            fecha_salida = salida.ToLongTimeString();
            motivo = CbMotivo.Text;
            carrera = CbMotivo.Text;
            edificio = CbEdificio.Text;
            aula = CbAula.Text;

            E_edificio usuario = new E_edificio
            {
                Nombre_vis1 = nombre,
                Apellido_vis1 = apellido,
                Correo_vis1 = correo,
                Hora_entrada1 = fecha_entrada,
                Hora_salida1 = fecha_salida,
                Motivo1 = motivo,
                Carrera_vis1 = carrera,
                Edificio1 = edificio,
                Aula1 = aula
            };

            try
            {
                objedificio.Isert_Visitante(usuario);
                MessageBox.Show("Registro agregado exitosamente.");
            }
            catch (Exception e)
            {
                MessageBox.Show($"Ocurrió un error: {e.Message}");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Insertar();
        }

        private void CbEdificio_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Obtener el edificio seleccionado
            string edificio = CbEdificio.Text;

            // Cargar las aulas del edificio seleccionado
            if (edificio == "E1")
            {
                foreach (var aula in objEdificio.E1)
                {
                    CbAula.Items.Add(aula);
                }
            }
            else if (edificio == "E2")
            {
                foreach (var aula in objEdificio.E2)
                {
                    CbAula.Items.Add(aula);
                }
            }
            else if (edificio == "E3")
            {
                foreach (var aula in objEdificio.E3)
                {
                    CbAula.Items.Add(aula);
                }
            }
            else if (edificio == "E4")
            {
                foreach (var aula in objEdificio.E4)
                {
                    CbAula.Items.Add(aula);
                }
            }
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login ver = new Login();
            ver.Show();
        }
    }
}
