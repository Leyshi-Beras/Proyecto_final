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
    public partial class Actualizar : Form
    {
        string agregar;
        string eliminar;
        string edificio;

        public Actualizar()
        {
            InitializeComponent();
        }

        N_edificio objEdificio = new N_edificio();

        private void Actualizar_Load(object sender, EventArgs e)
        {
            

        }

        private void Agregar_aula()
        {
            agregar = TxtAula.Text;
            edificio = CbEdificio.Text;

            // Agregar el aula a la lista correspondiente
            if (edificio == "E1")
            {
                objEdificio.E1.Add(agregar);
            }
            else if (edificio == "E2")
            {
                objEdificio.E2.Add(agregar);
            }
            else if (edificio == "E3")
            {
                objEdificio.E3.Add(agregar);
            }
            else if (edificio == "E4")
            {
                objEdificio.E4.Add(agregar);
            }

            // Actualizar la lista de aulas mostrada
            listasAD();
        }

        private void Eliminar_aula()
        {
            // Obtener el aula a eliminar y el edificio seleccionado
            eliminar = CbAula.Text;
            edificio = CbEdificio.Text;

            // Eliminar el aula de la lista correspondiente
            if (edificio == "E1")
            {
                objEdificio.E1.Remove(eliminar);
            }
            else if (edificio == "E2")
            {
                objEdificio.E2.Remove(eliminar);
            }
            else if (edificio == "E3")
            {
                objEdificio.E3.Remove(eliminar);
            }
            else if (edificio == "E4")
            {
                objEdificio.E4.Remove(eliminar);
            }

            // Actualizar la lista de aulas mostrada
            listasAD();
        }

        private void listasAD()
        {
            CbAula.Items.Clear();

            // Obtener el edificio seleccionado
            edificio = CbEdificio.Text;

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

        private void CbEdificio_SelectedIndexChanged(object sender, EventArgs e)
        {
            listasAD();
        }

        private void BtnEdificio_Click(object sender, EventArgs e)
        {
            
        }

        private void BtnAgregaraula_Click(object sender, EventArgs e)
        {
            Agregar_aula();
        }

        private void BtnEliminaraula_Click(object sender, EventArgs e)
        {
            Eliminar_aula();
        }

        private void BtnAtras_Click(object sender, EventArgs e)
        {
            this.Close();
            Nuevo_usuario ver = new Nuevo_usuario();
            ver.Show();
        }
    }
}
