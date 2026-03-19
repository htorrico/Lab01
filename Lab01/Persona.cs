using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01
{
    internal class Persona
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public int Edad { get; set; }

        public string esMayorEdad()
        {
            string mensaje = "";
            if (Edad >= 18)
                mensaje= "Es mayor de edad";
            else
                mensaje= "Es menor de edad";

            return mensaje;
        }
        public void duplicarEdad()
        {
            Edad = Edad * 2;
        }


    }
}
