namespace ConsoleApp9
{
    internal class Program
    {
        static void Main()
        {
            MyStack stack = new MyStack();

            stack.Push("Sandro");
            stack.Push("Demetre");
            stack.Push("Shalva");
            stack.Push("Nana");

            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Peek());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());
            //Console.WriteLine(stack.Pop());

            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }

            MyQueue queue = new MyQueue();

            queue.Enqueue("Sandro");
            queue.Enqueue("Demetre");
            queue.Enqueue("Shalva");
            queue.Enqueue("Nana");

            Console.WriteLine("\nQueue:");
            while (queue.Count > 0)
            {
                Console.WriteLine(queue.Dequeue());
            }
        }
    }
    class MyStack
    {
        private object[] items = new object[0];

        public int Count
        {
            get
            {
                return items.Length;
            }
        }

        public void Push(object item)
        {
            Array.Resize(ref items, items.Length + 1);
            items[items.Length - 1] = item;
        }

        public object Pop()
        {
            if (items.Length == 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            object item = items[items.Length - 1];
            Array.Resize(ref items, items.Length - 1);
            return item;
        }

        public object Peek()
        {
            if (items.Length == 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return items[items.Length - 1];
        }
    }

    class MyQueue
    {
        private object[] items = new object[0];

        public int Count
        {
            get
            {
                return items.Length;
            }
        }

        public void Enqueue(object item)
        {
            Array.Resize(ref items, items.Length + 1);
            items[items.Length - 1] = item;
        }

        public object Dequeue()
        {
            if (items.Length == 0)
            {
                throw new InvalidOperationException("Queue is empty.");
            }

            object item = items[0];
            for (int i = 0; i < items.Length - 1; i++)
            {
                items[i] = items[i + 1];
            }

            Array.Resize(ref items, items.Length - 1);
            return item;
        }

        public object Peek()
        {
            if (items.Length == 0)
            {
                throw new InvalidOperationException("Queue is empty.");
            }

            return items[0];
        }
    }
}
