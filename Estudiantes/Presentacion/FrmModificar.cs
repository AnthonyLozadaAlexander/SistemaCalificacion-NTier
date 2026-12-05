using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estudiantes.Presentacion {
    public partial class FrmModificar : Form {

        private Estudiante eModificar; // referencia
        private string nombre;
        private double nota;
        public FrmModificar(Estudiante e) {
            InitializeComponent();
            eModificar = e;

            txtNombre.Text = eModificar.Nombre;
            txtNota.Text = e.Nota.ToString();
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public double Nota { get => nota; set => nota = value; }

        private void btnRegistrar_Click(object sender, EventArgs e) {
            Nombre = txtNombre.Text;
            Nota = Double.Parse(txtNota.Text);
                                                
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
