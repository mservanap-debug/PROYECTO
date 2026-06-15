using System;

namespace SCI_Biblioteca
{
    public class Sensores
    {
        static Random rng = new Random();

        public static void VerificarSensores()
        {
            int[] temperaturas = new int[3];

            bool incendioDetectado = false;
            bool alarmaActivada = false;

            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine(" VERIFICACION DE SENSORES");
            Console.WriteLine("====================================");
            Console.WriteLine();

            for (int i = 0; i < temperaturas.Length; i++)
            {
                temperaturas[i] = rng.Next(30, 80);

                Console.WriteLine($"Sensor {i + 1}: {temperaturas[i]} °C");

                if (temperaturas[i] >= 60)
                {
                    incendioDetectado = true;
                }
            }

            Console.WriteLine();

            if (incendioDetectado)
            {
                alarmaActivada = true;

                Alarmas.VerificarTemperatura(
                    temperaturas[0],
                    temperaturas[1],
                    temperaturas[2]
                );
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("ESTADO DEL SISTEMA: ESTABLE");

                Console.ResetColor();
            }

            Historial.historial.Add(
                new RegistroRevision(
                    DateTime.Now,
                    temperaturas,
                    alarmaActivada
                )
            );
        }
    }
}


