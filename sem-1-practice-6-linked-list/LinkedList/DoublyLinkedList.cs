namespace LinkedList;

public class DoublyLinkedList
{
    private Element? _head;
    private Element? _tail;
    private int _count;

    private class Element(int value)
    {
        public int Value = value;
        public Element? Next;
        public Element? Prev;
    }

    public int Count => _count;

    public void InsertAt(int index, int value)
    {
        if (index < 0 || index > _count)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 0)
        {
            InsertAtBegin(value);
            return;
        }
        if (index == _count)
        {
            InsertAtEnd(value);
            return;
        }

        Element current = _head!;
        for (int i = 0; i < index; i++)
            current = current.Next!;

        Element newElem = new(value)
        {
            Prev = current.Prev,
            Next = current
        };
        current.Prev!.Next = newElem;
        current.Prev = newElem;

        _count++;
    }

    public void InsertAtBegin(int value)
    {
        Element newElem = new(value);
        if (_head is null)
        {
            _head = newElem;
            _tail = newElem;
        }
        else
        {
            newElem.Next = _head;
            _head.Prev = newElem;
            _head = newElem;
        }
        _count++;
    }

    public void InsertAtEnd(int value)
    {
        Element newElem = new(value);
        if (_tail is null)
        {
            _head = newElem;
            _tail = newElem;
        }
        else
        {
            newElem.Prev = _tail;
            _tail.Next = newElem;
            _tail = newElem;
        }
        _count++;
    }

    public int GetAt(int index)
    {
        if (index < 0 || index >= _count)
            throw new ArgumentOutOfRangeException(nameof(index));

        Element current = _head!;
        for (int i = 0; i < index; i++)
            current = current.Next!;
        return current.Value;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _count)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 0)
        {
            RemoveAtBegin();
            return;
        }
        if (index == _count - 1)
        {
            RemoveAtEnd();
            return;
        }

        Element current = _head!;
        for (int i = 0; i < index; i++)
            current = current.Next!;

        current.Prev!.Next = current.Next;
        current.Next!.Prev = current.Prev;

        _count--;
    }

    public void RemoveAtBegin()
    {
        if (_head is null)
            throw new InvalidOperationException("List is empty");
        if (_head.Next is null)
        {
            _head = null;
            _tail = null;
        }
        else
        {
            _head = _head.Next;
            _head.Prev = null;
        }
        _count--;
    }

    public void RemoveAtEnd()
    {
        if (_tail is null)
            throw new InvalidOperationException("List is empty");
        if (_tail.Prev is null)
        {
            _head = null;
            _tail = null;
        }
        else
        {
            _tail = _tail.Prev;
            _tail.Next = null;
        }
        _count--;
    }

    public int[] ToArray()
    {
        int[] result = new int[_count];
        Element? current = _head;
        for (int i = 0; i < _count; i++)
        {
            result[i] = current!.Value;
            current = current.Next;
        }
        return result;
    }

    public int[] ToReverseArray()
    {
        int[] result = new int[_count];
        Element? current = _tail;
        for (int i = _count - 1; i >= 0; i--)
        {
            result[i] = current!.Value;
            current = current.Prev;
        }
        return result;
    }
}