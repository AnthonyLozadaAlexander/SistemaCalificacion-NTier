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
            bool registro = false;
            string nombre = txtNombre.Text;

            if (!Double.TryParse(txtNota.Text, out double nota)){ // valida
                MessageBox.Show("Nota Invalida", "REGISTRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            registro = negocio.Registrar(nombre, nota);
            if (registro) {
                MessageBox.Show("Registro Exitoso", "REGISTRO");
            }
            else {
                MessageBox.Show("Registro No Valido", "REGISTRO");
            }
        }
    }
}
