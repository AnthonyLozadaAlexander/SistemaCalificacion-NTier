using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entidades;

namespace Datos {
    public class EstudianteDatos {
        
        private static readonly List<Estudiante> EstudiantesDatos = new List<Estudiante>();

        private static int idSiguiente;

        public List<Estudiante> ListaE() => new List<Estudiante>(EstudiantesDatos); // copia de la lista original

        public void Guardar(String nombre, Double nota) {
            
            EstudiantesDatos.Add(new Estudiante(++idSiguiente, nombre, nota));
        }

        public int ConsultarID(string nombre) {
            var id = (from e in EstudiantesDatos where e.Nombre == nombre select e.ID).FirstOrDefault();

             return id;
        }

        public bool Actualizar(int ID, string nombre, double nota) {
            bool actualizado = false;
            var Estudiante = (from e in EstudiantesDatos
                           where e.ID == ID
                           select e).FirstOrDefault();

            if(Estudiante != null) {
                Estudiante.Nombre = nombre;
                Estudiante.Nota = nota;
                actualizado = true;
            }

            return actualizado;
        }

        public bool Eliminar(int ID) {
            bool eliminado = false;

            var Estudiante = (from e in EstudiantesDatos
                              where e.ID == ID
                              select e).FirstOrDefault();


            if (Estudiante != null) {
                int index = EstudiantesDatos.IndexOf(Estudiante);
                EstudiantesDatos.RemoveAt(index);
                eliminado = true;
                
            }

            return eliminado;
        }

        
    }
}
