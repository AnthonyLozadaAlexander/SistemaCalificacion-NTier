using System;

namespace Entidades {
    public class Estudiante {

        private int ID_;
        private String nombre;
        private double nota;

        public Estudiante(int ID, string nombre, double nota) {
            this.ID_ = ID;
            this.nombre = nombre;
            this.nota = nota;
        }

        public int ID { get => ID_; set => ID_ = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public double Nota { get => nota; set => nota = value; }
        public override string ToString() => $"ID: {ID_}, Nombre: {nombre}, Nota: {nota}";

    }
}
