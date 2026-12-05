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

        public bool Modificar(int id, string nombre, double nota) {
            
            if (id <= 0 || (nota < 0 || nota > 10)) {
                return false; // invalido
            }

            if (String.IsNullOrWhiteSpace(nombre)) {
                return false; // invalido
            }

            return datos.Actualizar(id, nombre, nota);
            
        }

        public bool Eliminar(int id) {
            if (id <= 0) {
                
                return false;
            }

            return datos.Eliminar(id);
        }

        public Estudiante Consultar(int id) {

            // devuelve el primero que encuentre por ID
            Estudiante consulta = datos.ListaE().FirstOrDefault(e => e.ID == id);
            return consulta;
        }

        
        public List<Estudiante> obtenerLista() => datos.ListaE();
    }
}
