using System.Collections;
using System.Diagnostics;

namespace ConsoleApp9;

class Program
{
    static void Main()
    {
        const int count = 1_000_000;
        Stopwatch stopwatch = new Stopwatch();

        long stackResult = 0;
        Console.WriteLine($"Starting Stack testing for {count} iterations");
        stopwatch.Restart();
        Stack stack = new Stack();
        for (int i = 0; i < count; i++)
        {
            stack.Push(i);
        }
        while (stack.Count > 0)
        {
            stackResult += (int)stack.Pop();
        }
        stopwatch.Stop();
        Console.WriteLine($"Milliseconds: {stopwatch.ElapsedMilliseconds}");
        Console.WriteLine($"Ticks: {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result: {stackResult}");
        Console.WriteLine();

        long mystackResult = 0;
        Console.WriteLine($"Starting MyStack testing for {count} iterations");
        stopwatch.Restart();
        MyStack mystack = new MyStack();
        for (int i = 0; i < count; i++)
        {
            mystack.Push(i);
        }
        while (mystack.Count > 0)
        {
            mystackResult += (int)mystack.Pop();
        }
        stopwatch.Stop();
        Console.WriteLine($"Milliseconds: {stopwatch.ElapsedMilliseconds}");
        Console.WriteLine($"Ticks: {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result: {mystackResult}");
        Console.WriteLine();

        if (stackResult == mystackResult)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Stack results are equal.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Stack results are not equal.");
        }
        Console.ResetColor();
        Console.WriteLine();

    }
}
