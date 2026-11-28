using System;
using System.Collections.Generic;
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

        private bool modificar(string nombre, double nota) {
            
            if (String.IsNullOrWhiteSpace(nombre) || (nota < 0 || nota > 10)) {
                return false; // invalido
            }

            var consultID = datos.consultarID(nombre);
            datos.actualizar(consultID, nota);
            return true;
        }
    }
}
