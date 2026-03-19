using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01
{
    internal class Alumno : Persona
    {
        public string Carrera { get; set; }
        public int Semestre { get; set; }
        public int Nota { get; set; }


        public string esAprobado(int notaMinima)
        {
            string mensaje = "";

            if (Nota >= notaMinima)
                mensaje = "Aprobado";
            else
                mensaje = "Desaprobado";

            return mensaje;
        }
    }
}
