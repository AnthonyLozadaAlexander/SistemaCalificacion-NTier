using System;
using System.Collections.Generic;
using System.Text;

using Datos;

namespace Negocios {
    public class EstudianteNegocio {
        EstudianteDatos datos = new EstudianteDatos();

        public bool Registrar(string nombre, double nota) {
            string mensaje = "";
            if (String.IsNullOrWhiteSpace(nombre) || (nota < 0 || nota > 10)) {
                return false; // invalido
            }

            datos.Guardar(nombre, nota);
            return true; // valido

        }
    }
}
