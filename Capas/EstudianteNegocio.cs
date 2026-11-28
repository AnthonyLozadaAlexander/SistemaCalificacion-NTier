using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Datos;
using Entidades;

namespace Negocios {
    public class EstudianteNegocio {
        EstudianteDatos datos = new EstudianteDatos();

        public bool Registrar(string nombre, double nota) {
            
            if (String.IsNullOrWhiteSpace(nombre) || (nota < 0 || nota > 10)) {
                return false; // invalido
            }

            datos.Guardar(nombre, nota);
            return true; // valido

        }

        public bool Modificar(int id, double nota) {
            
            if (id == null || (nota < 0 || nota > 10)) {
                return false; // invalido
            }

            datos.actualizar(id, nota);
            return true;
        }

        public bool Eliminar(int id) {
            if (id != null) {
                datos.eliminar(id);
                return true;
            }

            return false;
        }

        public Estudiante Consultar(int id) {
            Estudiante consulta = datos.ListaE().FirstOrDefault(e => e.ID == id);
            return consulta;
        }

        public String listarEstudiantes() {
            StringBuilder sb = new StringBuilder();
            foreach(Estudiante e in datos.ListaE()) {
                sb.AppendLine(e.ToString());
            }

            return sb.ToString();
        }
    }
}
