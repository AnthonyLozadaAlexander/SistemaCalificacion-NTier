using System;

namespace Entidades {
    public class Estudiante {

        private int ID_;
        private String nombre;
        private double nota;

        public Estudiante(int ID, string nombre, double nota) {
            this.nombre = nombre;
            this.nota = nota;
            this.ID_ = ID;
        }

        
        public string Nombre { get => nombre; set => nombre = value; }
        public double Nota { get => nota; set => nota = value; }
        public int ID { get => ID_; set => ID_ = value; }

        public override string ToString() => $"ID[{ID}] {Environment.NewLine}" +
            $"Nombre: {nombre} {Environment.NewLine}" +
            $"Nota: {nota} {Environment.NewLine}";

    }
}
