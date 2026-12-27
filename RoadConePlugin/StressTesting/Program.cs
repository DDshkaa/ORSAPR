namespace StressTesting
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Microsoft.VisualBasic.Devices;
    using Model;
    using Wrapper;

    /// <summary>
    /// Консольное приложение для проведения нагрузочного тестирования плагина.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу нагрузочного тестирования.
        /// </summary>
        private static void Main()
        {
            var builder = new ConeBuilder();
            var stopWatch = new Stopwatch();
            var parameters = new ConeParameters();
            var streamWriter = new StreamWriter("log.txt");
            var count = 0;
            const double GigabyteInByte = 0.000000000931322574615478515625;

            while (true)
            {
                stopWatch.Start();
                builder.Build(parameters);
                CloseActiveDocument();
                stopWatch.Stop();

                var computerInfo = new ComputerInfo();
                var usedMemory = (computerInfo.TotalPhysicalMemory
                    - computerInfo.AvailablePhysicalMemory)
                    * GigabyteInByte;

                streamWriter.WriteLine(
                    $"{++count}\t{stopWatch.Elapsed:hh\\:mm\\:ss\\.fff}\t{usedMemory}");
                streamWriter.Flush();
                stopWatch.Reset();
            }
        }

        /// <summary>
        /// Закрывает активный документ детали в запущенном экземпляре КОМПАС-3D без сохранения.
        /// </summary>
        private static void CloseActiveDocument()
        {
            var kompas = (KompasObject)Marshal.GetActiveObject("KOMPAS.Application.5");
            var document3D = (ksDocument3D)kompas.ActiveDocument3D();
            if (document3D != null)
            {
                document3D.close();
            }
        }
    }
}