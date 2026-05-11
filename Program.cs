using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SystemProgramming
{
    class Program
    {
        static async Task Main(string[] args)
        {
            ProcessStartInfo proc1Info = new ProcessStartInfo("open", "-a TextEdit");
            ProcessStartInfo proc2Info = new ProcessStartInfo("open", "-a Calculator");

            Console.WriteLine("Запуск процесів...");
            
            Process p1 = Process.Start(proc1Info);
            Process p2 = Process.Start(proc2Info);

            if (p1 == null || p2 == null)
            {
                Console.WriteLine("Помилка при створенні дескрипторів.");
                return;
            }

            Console.WriteLine("Моніторинг запущено 10 секунд");
            
            Task waitP1 = p1.WaitForExitAsync();
            Task waitP2 = p2.WaitForExitAsync();
            Task delayTask = Task.Delay(10000); 

            Task firstFinished = await Task.WhenAny(waitP1, waitP2, delayTask);

            if (firstFinished != delayTask)
            {
                Console.WriteLine("Один з процесів завершився самостійно. Очікування 5 сек перед завершенням іншого...");
                await Task.Delay(5000);
                
                if (!p1.HasExited) p1.Kill();
                if (!p2.HasExited) p2.Kill();
                Console.WriteLine("Інший процес примусово завершено.");
            }
            else
            {
                Console.WriteLine("10 секунд минуло. Примусово завершуємо перший процес...");
                if (!p1.HasExited) p1.Kill();
                
                Console.WriteLine("Очікування 3 секунди перед завершенням другого...");
                await Task.Delay(3000);
                
                if (!p2.HasExited) p2.Kill();
                Console.WriteLine("Другий процес примусово завершено.");
            }

            p1.Dispose();
            p2.Dispose();

            Console.WriteLine("Роботу програми завершено.");
        }
    }
}