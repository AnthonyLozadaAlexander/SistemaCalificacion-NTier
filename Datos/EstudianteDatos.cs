using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entidades;

namespace Datos {
    public class EstudianteDatos {
        private int siguienteID = 0;
        private static List<Estudiante> EstudiantesDatos = new List<Estudiante>();
        public void Guardar(String nombre, Double nota) {
            siguienteID++;
            EstudiantesDatos.Add(new Estudiante(siguienteID, nombre, nota));
        }

        public List<Estudiante> ListaE() => EstudiantesDatos;

        public int consultarID(string nombre) {
            var id = (from e in EstudiantesDatos where e.Nombre == nombre select e.ID).FirstOrDefault();

             return id;
        }

        public bool actualizar(int ID, double nota) {
            bool actualizado = false;
            var Estudiante = (from e in EstudiantesDatos
                           where e.ID == ID
                           select e).FirstOrDefault();

            if(Estudiante != null) {
                
                Estudiante.Nota = nota;
                actualizado = true;
            }

            return actualizado;
        }

        public bool eliminar(int ID) {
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
