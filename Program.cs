using System;
using System.Collections.Generic;

namespace SistemaColaAtraccion
{
    class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
    }


    class Program
    {
        static Queue<Persona> cola = new Queue<Persona>();

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine(" SISTEMA ATRACCION PARQUE");
                Console.WriteLine("================================");
                Console.WriteLine("1. Registrar visitante");
                Console.WriteLine("2. Mostrar cola de espera");
                Console.WriteLine("3. Ingresar persona a la atracción");
                Console.WriteLine("4. Mostrar reporte");
                Console.WriteLine("5. Salir");

                Console.Write("\nSeleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());


                switch (opcion)
                {
                    case 1:
                        RegistrarPersona();
                        break;

                    case 2:
                        MostrarCola();
                        break;

                    case 3:
                        AtenderPersona();
                        break;

                    case 4:
                        Reporte();
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 5);

        }


        static void RegistrarPersona()
        {
            Console.Clear();

            Console.Write("Nombre del visitante: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Persona persona = new Persona(nombre, edad);

            cola.Enqueue(persona);

            Console.WriteLine("\nVisitante agregado correctamente");
        }


        static void MostrarCola()
        {
            Console.Clear();

            Console.WriteLine("====== PERSONAS EN ESPERA ======");

            int numero = 1;

            foreach (Persona persona in cola)
            {
                Console.WriteLine(
                    numero + ". " + persona.Nombre +
                    " - Edad: " + persona.Edad);

                numero++;
            }


            if (cola.Count == 0)
            {
                Console.WriteLine("No existen visitantes");
            }
        }


        static void AtenderPersona()
        {
            Console.Clear();

            if (cola.Count > 0)
            {
                Persona persona = cola.Dequeue();

                Console.WriteLine(
                    persona.Nombre +
                    " ingresó a la atracción");
            }
            else
            {
                Console.WriteLine("La cola está vacía");
            }
        }


        static void Reporte()
        {
            Console.Clear();

            Console.WriteLine("========= REPORTE =========");

            Console.WriteLine(
                "Personas esperando: " + cola.Count);

            Console.WriteLine(
                "Estructura utilizada: COLA FIFO");
        }
    }
}
