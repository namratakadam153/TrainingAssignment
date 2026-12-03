using System.Threading;
namespace SimpleThreadExample;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"main thread is running on thread {Thread.CurrentThread.ManagedThreadId}");

    }
}
