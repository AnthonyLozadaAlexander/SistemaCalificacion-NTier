using Entidades;
using Estudiantes.Presentacion;
using Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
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

        private Estudiante seleccionadoE => tablaE.CurrentRow?.DataBoundItem as Estudiante; // la seleccion de una fila me la devuelve como objeto estudiante

        public void configurarTabla() {
            tablaE.ReadOnly = true; // la tabla no se pueda modificar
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
                actualizarTabla();
                limpiar();
                MessageBox.Show("Registro Exitoso", "REGISTRO");
            }
            else {
                MessageBox.Show("Registro No Valido", "REGISTRO");
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e) {
            Estudiante E = seleccionadoE;
            if(E != null) {
                txtInformacion.Text = E.ToString();
            }

        }

        private void limpiar() {
            txtNota.Clear();
            txtNombre.Clear();
            txtInformacion.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e) {
            Estudiante E = seleccionadoE;
            bool elim = false;
            if(E != null) {
                DialogResult op = MessageBox.Show("Desea Eliminar?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(op == DialogResult.Yes) {
                    elim = negocio.Eliminar(E.ID);
                    if (elim) {
                        actualizarTabla();
                        limpiar();
                        MessageBox.Show("Eliminado Con Exito");
                    }
                    
                    
                }
                
            }
        }

        private void btnModificar_Click(object sender, EventArgs e) {
            Estudiante E = seleccionadoE;
            bool mod = false;
            using (FrmModificar frm = new FrmModificar(E)){

                if(frm.ShowDialog() == DialogResult.OK) {
                    mod = negocio.Modificar(E.ID, frm.Nombre, frm.Nota);
                    if (mod) {
                        actualizarTabla();
                        MessageBox.Show("Modificado Con Exito");
                    }
                    
                }
            }
        }
    }
}
