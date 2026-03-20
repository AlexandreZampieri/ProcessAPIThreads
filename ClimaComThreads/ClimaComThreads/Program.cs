using System;
using System.Net.Http;
using System.Threading;

class Program
{
    static string apiKey = "1b8bf480ceb8c6f7f989976fbff3c87b";

    static void Main()
    {
        Thread t1 = new Thread(() => BuscarClima("Sao Paulo,BR"));
        Thread t2 = new Thread(() => BuscarClima("Santos,BR"));
        Thread t3 = new Thread(() => BuscarClima("Cubatao,BR"));

        t1.Start();
        t2.Start();
        t3.Start();

        t1.Join();
        t2.Join();
        t3.Join();

        Console.WriteLine("Todas as threads finalizaram.");
    }

    static void BuscarClima(string cidade)
    {
        try
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&appid={apiKey}&units=metric&lang=pt_br";

                // Segundo as minhas pesquisas, Thread não suporta `async`,entao tive que usar o .Result:
                var response = client.GetAsync(url).Result;
                var json = response.Content.ReadAsStringAsync().Result;

                Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId}");
                Console.WriteLine($"Cidade: {cidade}");
                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine(json);
                Console.WriteLine("----------------------------");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro na cidade {cidade}: {ex.Message}");
        }
    }
}