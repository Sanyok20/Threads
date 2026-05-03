namespace Threads
{
    using System;
    using System.Linq;
    using System.Threading;

    class Program
    {
        static int[] numbers;

        static void Main()
        {
            Console.Write("Choose task (1-5) : ");
            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 4:
                    Task4();
                    break;
                case 5:
                    Task5();
                    break;
                default:
                    Console.WriteLine("Incorrect choice");
                    break;
            }
        }

        static void Task1()
        {
            Thread t = new Thread(() =>
            {
                for (int i = 0; i <= 50; i++)
                {
                    Console.WriteLine(i);
                    Thread.Sleep(50);
                }
            });

            t.Start();
            t.Join();
        }

        static void Task2()
        {
            Console.Write("Start : ");
            int start = int.Parse(Console.ReadLine()!);

            Console.Write("End : ");
            int end = int.Parse(Console.ReadLine()!);

            Thread t = new Thread(() =>
            {
                for (int i = start; i <= end; i++)
                {
                    Console.WriteLine(i);
                    Thread.Sleep(50);
                }
            });

            t.Start();
            t.Join();
        }

        static void Task3()
        {
            Console.Write("Satrt : ");
            int start = int.Parse(Console.ReadLine()!);

            Console.Write("End : ");
            int end = int.Parse(Console.ReadLine()!);

            Console.Write("Threads quantity : ");
            int count = int.Parse(Console.ReadLine()!);

            int range = Math.Max(1, (end - start + 1) / count);

            Thread[] threads = new Thread[count];

            for (int i = 0; i < count; i++)
            {
                int s = start + i * range;
                int e = (i == count - 1) ? end : s + range - 1;

                threads[i] = new Thread(() =>
                {
                    for (int j = s; j <= e; j++)
                    {
                        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} : {j}");
                        Thread.Sleep(20);
                    }
                });

                threads[i].Start();
            }

            foreach (var t in threads)
                t.Join();
        }

        static void Task4()
        {
            numbers = new int[10000];
            Random rand = new Random();

            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rand.Next(1, 1000);

            Thread t1 = new Thread(() => Console.WriteLine("Min : " + numbers.Min()));
            Thread t2 = new Thread(() => Console.WriteLine("Max : " + numbers.Max()));
            Thread t3 = new Thread(() => Console.WriteLine("Avg : " + numbers.Average()));

            t1.Start();
            t2.Start();
            t3.Start();

            t1.Join();
            t2.Join();
            t3.Join();
        }

        static void Task5()
        {
            numbers = new int[10000];
            Random rand = new Random();

            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rand.Next(1, 100);

            Thread t1 = new Thread(() =>
            {
                foreach (var n in numbers)
                    Console.Write(n + " ");
                Console.WriteLine();
            });

            Thread t2 = new Thread(() => Console.WriteLine("Min : " + numbers.Min()));
            Thread t3 = new Thread(() => Console.WriteLine("Max : " + numbers.Max()));
            Thread t4 = new Thread(() => Console.WriteLine("Avg : " + numbers.Average()));

            t1.Start();
            t2.Start();
            t3.Start();
            t4.Start();

            t1.Join();
            t2.Join();
            t3.Join();
            t4.Join();
        }
    }
}
