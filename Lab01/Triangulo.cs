using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01
{
    internal class Triangulo
    {
        public Vertice V1 { get; set; }
        public Vertice V2 { get; set; }
        public Vertice V3 { get; set; }
       
        private double calcularLadoA()
        {
            return Operacion.calcularDistancia(V1, V2);
        }
        private double calcularLadoB()
        {
            return Operacion.calcularDistancia(V2, V3);
        }

        private double calcularLadoC()
        {
            return Operacion.calcularDistancia(V1, V3);
        }

        public double calcularPerimetro()
        {
            return  calcularLadoA() + calcularLadoB() + calcularLadoC();
        }
    }
}
