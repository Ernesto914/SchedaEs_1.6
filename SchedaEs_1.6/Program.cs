using System.Threading.Tasks.Dataflow;

class Program
{
    static int contatore = 0;

    static void IncrementaTanteVolte()
    {
        for (int i = 0; i < 10000; i++)
            contatore++;
    } 

    static void Main()
    {
        contatore = 0;

        var thread1 = new Thread(() => { IncrementaTanteVolte(); });
        var thread2 = new Thread(() => { IncrementaTanteVolte(); });

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine(contatore);
    }
}

