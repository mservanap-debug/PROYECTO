using System;
using System.Threading;

namespace SCI_Biblioteca
{
    public class Alarmas
    {
        public static void VerificarTemperatura(int sensorA, int sensorB, int sensorC)
        {
            string sensoresEnRiesgo = "";

            if (sensorA >= 60)
            {
                sensoresEnRiesgo += $"Sensor 1 -> {sensorA} °C\n";
            }

            if (sensorB >= 60)
            {
                sensoresEnRiesgo += $"Sensor 2 -> {sensorB} °C\n";
            }

            if (sensorC >= 60)
            {
                sensoresEnRiesgo += $"Sensor 3 -> {sensorC} °C\n";
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine(" TEMPERATURA CRITICA DETECTADA");
            Console.WriteLine("====================================");
            Console.WriteLine();

            Console.WriteLine(sensoresEnRiesgo);

            Console.WriteLine("ACTIVANDO PROTOCOLO DE EVACUACION...");
            Console.WriteLine("ACTIVANDO LUCES DE EMERGENCIA...");
            Console.WriteLine("NOTIFICANDO AL PANEL CENTRAL...");
            Console.WriteLine("PREPARANDO SIRENAS...");

            Console.ResetColor();

            Thread.Sleep(5000);

            ActivarAlarma();
        }

        public static void ActivarAlarma()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("****************************************");
            Console.WriteLine("*      ALERTA DE INCENDIO DETECTADA    *");
            Console.WriteLine("****************************************");
            Console.WriteLine();

            Console.WriteLine("Panel Central Activado");
            Console.WriteLine("Sirena ACTIVADA");
            Console.WriteLine("Luces Estroboscopicas ACTIVADAS");
            Console.WriteLine();

            for (int i = 0; i < 6; i++)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;

                Console.Clear();

                Console.WriteLine("  !!!!!!!!!!!!!!!!  EVACUACION INMEDIATA  !!!!!!!!!!!!!!!!      ");

                Console.Beep(1200, 100);

                Thread.Sleep(200);

                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Red;

                Console.Clear();

                Console.WriteLine("  !!!!!!!!!!!!!!!!  EVACUACION INMEDIATA  !!!!!!!!!!!!!!!!      ");

                Console.Beep(1200, 100);

                Thread.Sleep(200);

                Console.ResetColor();

                Console.Clear();
            }

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine(" EVACUACION INMEDIATA");
            Console.WriteLine("====================================");
        }
    }

}


