using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorSmartTV
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CONFIGURACION SMART TV");

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Pulgadas: ");
            int pulgadas = int.Parse(Console.ReadLine());

            Console.Write("¿Es Premium? (s, n): ");
            bool esPremium = Console.ReadLine().ToLower() == "s";

            SmartTV tv = new SmartTV(marca, pulgadas, esPremium);

            int op;
            string aviso = "";
            do
            {
                Console.Clear();

                Console.WriteLine(" SMART TV ");
                Console.WriteLine("Codigo: " + tv.CodigoConfig);
                Console.WriteLine("Estado: " + (tv.Encendido ? "ON" : "OFF"));

                if (tv.Volumen == 0)
                    Console.WriteLine("Volumen: MUTE");
                else
                    Console.WriteLine("Volumen: " + tv.Volumen);

                Console.WriteLine("Canal: " + tv.CanalActual);

                if (!string.IsNullOrEmpty(aviso))
                {
                    Console.WriteLine("AVISO: " + aviso);
                }

                Console.WriteLine("1- Power");
                Console.WriteLine("2- CH +");
                Console.WriteLine("3- CH Numérico");
                Console.WriteLine("4- Vol +");
                Console.WriteLine("5- Vol -");
                Console.WriteLine("6- Salir");

                Console.Write("Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        aviso = tv.Power();
                        break;

                    case 2:
                        aviso = tv.CambiarCanal();
                        break;

                    case 3:
                        Console.Write("Ingrese número de canal: ");
                        int canalDestino = int.Parse(Console.ReadLine());
                        aviso = tv.CambiarCanal(canalDestino);
                        break;

                    case 4:
                        tv.RegularVolumen(true);
                        aviso = "";
                        break;

                    case 5:
                        tv.RegularVolumen(false);
                        aviso = "";
                        break;
                }

            } while (op != 6);
        }
    }
}