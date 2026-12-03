namespace TaskParallelLibraryExample;

internal class Program
{
    static void Main(string[] args)
    {
        //Task t1 = new Task(() =>
        //{
        //    Console.WriteLine($"Task 1 is running on thread {Thread.CurrentThread.ManagedThreadId}");
        //});

        //Task t2 = new Task(() =>
        //{
        //    Console.WriteLine($"Task 1 is running on thread {Thread.CurrentThread.ManagedThreadId}");
        //});

        Task<int> t1 = new Task<int>(() =>
        {
            
            return 12 * 12;
        });
        Task<string> t2 = new Task<string>(() =>
        {
            
            return "Hello, World!";
        });
        t1.Start();
        t2.Start();

        Console.WriteLine($"Task 1 result: {t1.Result}");
        Console.WriteLine($"Task 2 result: {t2.Result}");
        t1.Wait();
        t2.Wait();
        Console.WriteLine("All tasks completed.");
    }
}
