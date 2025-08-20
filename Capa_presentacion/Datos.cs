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
    public partial class Datos : Form
    {
        public Datos()
        {
            InitializeComponent();
        }

        private void bunifuCustomDataGrid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Datos_Load(object sender, EventArgs e)
        {

        }

        private void Datos_Load_1(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'sistema_control_edificiosDataSet11.Visitante' Puede moverla o quitarla según sea necesario.
            this.visitanteTableAdapter.Fill(this.sistema_control_edificiosDataSet11.Visitante);
            var color = Color.Black;
            dataGridView1.ForeColor = color;
        }

        private void visitanteBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void BtnAtras_Click(object sender, EventArgs e)
        {
            this.Hide();
            Nuevo_usuario ver = new Nuevo_usuario();
            ver.Show();
        }
    }
}
