namespace LinkedList;

public class SinglyLinkedList
{
    private Element? _head;

    private class Element(int value, Element? next = null)
    {
        public int Value = value;
        public Element? Next = next;
    }

    public void InsertAt(int index, int value)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 0)
        {
            InsertAtBegin(value);
            return;
        }

        Element current = _head ?? throw new ArgumentOutOfRangeException(nameof(index));
        int currentIndex = 0;

        while (current.Next != null && currentIndex < index - 1)
        {
            current = current.Next;
            currentIndex++;
        }

        if (currentIndex != index - 1)
            throw new ArgumentOutOfRangeException(nameof(index), index, "Index out of range");

        current.Next = new Element(value, current.Next);
    }

    public void InsertAtBegin(int value)
    {
        _head = new Element(value, _head);
    }

    public void InsertAtEnd(int value)
    {
        Element newElem = new(value);
        if (_head is null)
        {
            _head = newElem;
            return;
        }
        Element current = _head;
        while (current.Next != null)
            current = current.Next;
        current.Next = newElem;
    }

    public int GetAt(int index)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));

        Element? current = _head;
        int currentIndex = 0;
        while (current != null)
        {
            if (currentIndex == index)
                return current.Value;
            current = current.Next;
            currentIndex++;
        }
        throw new ArgumentOutOfRangeException(nameof(index), index, "Index out of range");
    }

    public void RemoveAt(int index)
    {
        if (index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 0)
        {
            RemoveAtBegin();
            return;
        }

        Element current = _head ?? throw new ArgumentOutOfRangeException(nameof(index));
        int currentIndex = 0;

        while (current.Next != null && currentIndex < index - 1)
        {
            current = current.Next;
            currentIndex++;
        }

        if (currentIndex != index - 1 || current.Next == null)
            throw new ArgumentOutOfRangeException(nameof(index), index, "Index out of range");

        current.Next = current.Next.Next;
    }

    public void RemoveAtBegin()
    {
        if (_head is null)
            throw new InvalidOperationException("List is empty");
        _head = _head.Next;
    }

    public void RemoveAtEnd()
    {
        if (_head is null)
            throw new InvalidOperationException("List is empty");
        if (_head.Next is null)
        {
            _head = null;
            return;
        }

        Element current = _head;
        while (current.Next!.Next != null)
            current = current.Next;
        current.Next = null;
    }

    public int[] ToArray()
    {
        List<int> result = [];
        Element? current = _head;
        while (current != null)
        {
            result.Add(current.Value);
            current = current.Next;
        }
        return result.ToArray();
    }

    public static void Main()
    {

    }
}