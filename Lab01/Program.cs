using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int edad = 37;
            string nombre = "Hugo";
            Console.WriteLine(nombre);
            Console.WriteLine(edad);
            Console.WriteLine("Hola mundo");


            Persona persona = new Persona();
            persona.Nombres = "Hugo";
            persona.Apellidos = "Torrico";
            persona.Edad = 37;

            Persona persona1 = new Persona
            {
                Nombres = "Juan",
                Apellidos = "Marquez",
                Edad = 37
            };

            Persona persona2 = new Persona
            {
                Nombres = "Paola",
                Apellidos = "Levano"
            };

            Console.WriteLine(persona.Nombres);
            Console.WriteLine(persona1.Nombres);
            Console.WriteLine(persona2.Nombres);

            int notaMinima = 13;


            Alumno alumno = new Alumno
            {
                Nombres = "Paola",
                Apellidos = "Levano",
                Carrera = "Sistemas",
                Semestre = 5,
                Nota = 12

            };
            Console.WriteLine(alumno.esAprobado(notaMinima));



            Console.Read();





        }
    }
}
