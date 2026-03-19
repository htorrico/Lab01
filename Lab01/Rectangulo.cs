using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01
{
    internal class Rectangulo
    {
        //Propiedades de navegación
        public Vertice V1 { get; set; }
        public Vertice V2 { get; set; }
        public Vertice V3 { get; set; }
        public Vertice V4 { get; set; }


        
        private double calcularBase()
        {
            return Operacion.calcularDistancia(V1,V2);
        }
        private double calcularAltura()
        {
            return Operacion.calcularDistancia(V2,V3);
        }

        public double calcularArea() {
            return calcularBase() * calcularAltura() ; 
        }
        public double calcularPerimetro()
        {
            return 2 * (calcularBase() + calcularAltura());
        }
    }
}
