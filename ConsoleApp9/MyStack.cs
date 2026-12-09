namespace ConsoleApp9;
class MyStack
{
    private object?[] items = new object?[4];
    private int count = 0;

    public int Count
    {
        get
        {
            return count;
        }
    }

    public void Push(object item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count] = item;
        count++;
    }

    public object Pop()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        count--;
        object item = items[count]!;
        items[count] = null;
        return item;
    }

    public object Peek()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        return items[count - 1]!;
    }
}
