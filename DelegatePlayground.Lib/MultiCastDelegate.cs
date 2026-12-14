using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatePlayground.Lib
{
    public class MultiCastDelegate
    {
       public delegate void ProgressionReport(int percentComplete);
        
        public static void HardWork(ProgressionReport report)
        {
            for (int i = 0; i <= 100; i++)
            {
                report(i * 10);
                Thread.Sleep(100);
            }
        }

        public static void WriteProgressToConsole(int percentComplete)
        {
            Console.WriteLine($"Progress: {percentComplete}%");
        }

        public static void WriteProgressToFile(int percentComplete)
        {
            using (StreamWriter writer = new StreamWriter("progress.txt", true))
            {
                writer.WriteLine($"Progress: {percentComplete}%");
            }
        }

        public static void Run()
        {
            ProgressionReport report = WriteProgressToConsole;
            report += WriteProgressToFile;
            HardWork(report);
        }


    }
}
