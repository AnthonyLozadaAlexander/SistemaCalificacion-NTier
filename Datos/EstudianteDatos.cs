using System;
using System.Collections.Generic;
using System.Text;

namespace Datos {
    public class EstudianteDatos {

        private static List<String> Estudiantes = new List<String>();
        public void Guardar(string nombre, double nota) {
            string estudiante = $"Nombre: {nombre} {Environment.NewLine} Nota: {nota} {Environment.NewLine}";
            Estudiantes.Add(estudiante);
        }

        public List<String> ListaE() => Estudiantes;

        public void mostrarS() => Estudiantes.ForEach(E => Console.WriteLine(E));
    }
}
