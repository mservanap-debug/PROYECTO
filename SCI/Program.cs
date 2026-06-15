using SCI_Biblioteca;
using System;
using System.Threading;

namespace SCI_Biblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\t\t\t\t╭────────────────────────────────────────────────────────────────────────────╮");
            Console.WriteLine("\t\t\t\t│             ++++     ++++   +++++++++++    ++++      ++++                  │");
            Console.WriteLine("\t\t\t\t│             ++++     ++++   ++++     +++   ++++++    ++++                  │");
            Console.WriteLine("\t\t\t\t│             ++++     ++++   ++++     +++   ++++ ++   ++++                  │");
            Console.WriteLine("\t\t\t\t│             ++++     ++++   +++++++++++    ++++  ++  ++++                  │");
            Console.WriteLine("\t\t\t\t│             ++++     ++++   ++++           ++++   ++ ++++                  │");
            Console.WriteLine("\t\t\t\t│             +++++++++++++   ++++           ++++    ++++++                  │");
            Console.WriteLine("\t\t\t\t│             +++++++++++++   ++++           ++++     +++++                  │");

            Console.ResetColor();

            Console.WriteLine("\t\t\t\t│                                                                            │");
            Console.WriteLine("\t\t\t\t│                   SISTEMA DE ALARMA CONTRA INCENDIOS                       │");
            Console.WriteLine("\t\t\t\t│                                                                            │");

            Console.WriteLine("\t\t\t\t│                   UNIVERSIDAD PRIVADA DEL NORTE - UPN                      │");

            Console.WriteLine("\t\t\t\t│                                                                            │");
            Console.WriteLine("\t\t\t\t│            Ing. MIRANDA CADENILLAS, Pedro David                            │");
            Console.WriteLine("\t\t\t\t│            Ing. ALTAMIRANO SALAZAR, Yamber Antoni                          │");
            Console.WriteLine("\t\t\t\t│            Ing. RODRIGUEZ VASQUEZ, Gamaniel Javier                         │");
            Console.WriteLine("\t\t\t\t│            Ing. MORI SERVAN, Angel Pablito                                 │");
            Console.WriteLine("\t\t\t\t│            Ing. VASQUEZ VASQUEZ, Cleiver                                   │");

            Console.WriteLine("\t\t\t\t│                                                                            │");
            Console.WriteLine("\t\t\t\t│                           GRUPO MARVS S.A                                  │");
            Console.WriteLine("\t\t\t\t│                                                                            │");

            Console.WriteLine("\t\t\t\t╰────────────────────────────────────────────────────────────────────────────╯");

            Console.WriteLine();

            Console.Write("\t\tPresione ENTER para continuar...");

            while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }

            Console.Clear();

            int opcion = 0;

            do
            {

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.DarkCyan;

                Console.WriteLine("╭───────────────────────────────────────────────╮");

                Thread.Sleep(100);

                Console.WriteLine("│                 PANEL CENTRAL                 │");
                Console.WriteLine("│   SISTEMA DE ALARMA CONTRA INCENDIOS - SCI    │");

                Thread.Sleep(100);

                Console.WriteLine("╰───────────────────────────────────────────────╯\n");

                Thread.Sleep(100);

                Console.ResetColor();

                Console.WriteLine("1. Verificar Sensores ");
                Console.WriteLine("2. Historial de registro");
                Console.WriteLine("3. Activar Alarma Manual");
                Console.WriteLine("4. Salir\n");

                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Sensores.VerificarSensores();
                        break;

                    case 2:
                        Historial.MostrarHistorial();
                        break;

                    case 3:
                        AlarmasManual.ActivarAlarmaManual();
                        break;

                    case 4:
                        Console.WriteLine("Sistema Finalizado");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }

                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();

            } while (opcion != 4);
        }
    }
}


