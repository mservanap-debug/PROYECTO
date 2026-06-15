
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCI_Biblioteca
{
    public class Historial
    {
        public static List<RegistroRevision> historial = new List<RegistroRevision>();

        public static void MostrarHistorial()
        {
            DateTime horaVerificacion;

            horaVerificacion = DateTime.Now;

            Console.WriteLine("==================================");
            Console.WriteLine("   HISTORIAL DE REGISTRO");
            Console.WriteLine("==================================");

            Console.WriteLine("Fecha y hora de verificacion:");
            Console.WriteLine(horaVerificacion);

            for (int i = 0; i < historial.Count; i++)
            {
                RegistroRevision r = historial[i];

                if (r.temperaturas[0] == 0)
                {
                    Console.WriteLine($"  {i + 1,2} | {r.hora:HH:mm:ss}   | (activacion manual)  | {(r.hubo_riesgo ? "SI " : "NO")}");
                }
                else
                {
                    Console.WriteLine($"  {i + 1,2} | {r.hora:HH:mm:ss}   | {r.temperaturas[0],2}°C | {r.temperaturas[1],2}°C | {r.temperaturas[2],2}°C | {(r.hubo_riesgo ? "SI " : "NO")}");
                }

                Console.WriteLine("Hora exacta:");
            }

            Console.WriteLine(horaVerificacion.ToString("HH:mm:ss"));

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}


