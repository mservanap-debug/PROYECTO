using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SCI_Biblioteca
{
    public class AlarmasManual
    {
        public static void ActivarAlarmaManual()
        {
            for (int i = 0; i < 6; i++)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;

                Console.Clear();

                Console.WriteLine(
                    "!!!!!!!! EVACUACION INMEDIATA !!!!!!!!"
                );

                Console.Beep(1800, 300);

                Thread.Sleep(200);

                Console.ResetColor();

                Console.Clear();
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(
                "************************************"
            );

            Console.WriteLine(
                "       ALARMA MANUAL ACTIVADA       "
            );

            Console.WriteLine(
                "************************************"
            );

            Console.ResetColor();
        }
    }
}
