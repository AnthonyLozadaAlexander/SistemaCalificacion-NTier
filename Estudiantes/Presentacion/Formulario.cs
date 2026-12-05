using Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estudiantes {
    public partial class Formulario : Form {
        EstudianteNegocio negocio = new EstudianteNegocio();
        public Formulario() {
            InitializeComponent();
            CenterToScreen();
            configurarTabla();
            actualizarTabla();
        }

        public void configurarTabla() {
            tablaE.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void actualizarTabla() {
            tablaE.DataSource = null;
            tablaE.DataSource = negocio.obtenerLista();
        }

        private void btnRegistrar_Click(object sender, EventArgs e) {

        }
    }
}
