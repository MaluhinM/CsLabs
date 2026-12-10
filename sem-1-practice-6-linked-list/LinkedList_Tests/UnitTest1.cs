using LinkedList;

namespace LinkedList_Tests;

[TestFixture]
public class SinglyLinkedListTests
{
    [Test]
    public void InsertAtBegin_AddsElementsToFront()
    {
        var list = new SinglyLinkedList();
        list.InsertAtBegin(3);
        list.InsertAtBegin(2);
        list.InsertAtBegin(1);

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void InsertAtEnd_AddsElementsToBack()
    {
        var list = new SinglyLinkedList();
        list.InsertAtEnd(1);
        list.InsertAtEnd(2);
        list.InsertAtEnd(3);

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void InsertAt_InsertsInMiddle()
    {
        var list = new SinglyLinkedList();
        list.InsertAtBegin(1);
        list.InsertAtEnd(3);
        list.InsertAt(1, 2);

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void InsertAt_InvalidIndex_Throws()
    {
        var list = new SinglyLinkedList();
        list.InsertAtBegin(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => list.InsertAt(5, 10));
    }

    [Test]
    public void GetAt_ReturnsCorrectValue()
    {
        var list = new SinglyLinkedList();
        list.InsertAtEnd(10);
        list.InsertAtEnd(20);
        list.InsertAtEnd(30);

        Assert.Multiple(() =>
        {
            Assert.That(list.GetAt(0), Is.EqualTo(10));
            Assert.That(list.GetAt(1), Is.EqualTo(20));
            Assert.That(list.GetAt(2), Is.EqualTo(30));
        });
    }

    [Test]
    public void RemoveAt_RemovesMiddleElement()
    {
        var list = new SinglyLinkedList();
        list.InsertAtBegin(1);
        list.InsertAtEnd(2);
        list.InsertAtEnd(3);

        list.RemoveAt(1);

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 3 }));
    }

    [Test]
    public void RemoveAtEnd_RemovesLastElement()
    {
        var list = new SinglyLinkedList();
        list.InsertAtBegin(1);
        list.InsertAtEnd(2);
        list.InsertAtEnd(3);

        list.RemoveAtEnd();

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 2 }));
    }
}

[TestFixture]
public class DoublyLinkedListTests
{
    [Test]
    public void InsertAndGet_WorksInBothDirections()
    {
        var list = new DoublyLinkedList();
        list.InsertAtEnd(2);
        list.InsertAtBegin(1);
        list.InsertAtEnd(4);
        list.InsertAt(2, 3);

        Assert.Multiple(() =>
        {
            Assert.That(list.ToArray(), Is.EqualTo(new[] { 1, 2, 3, 4 }));
            Assert.That(list.ToReverseArray(), Is.EqualTo(new[] { 1, 2, 3, 4 }));
        });
    }

    [Test]
    public void RemoveAt_RemovesCorrectNode()
    {
        var list = new DoublyLinkedList();
        for (int i = 1; i <= 5; i++)
            list.InsertAtEnd(i);

        list.RemoveAt(2);
        list.RemoveAtEnd();
        list.RemoveAtBegin();

        Assert.That(list.ToArray(), Is.EqualTo(new[] { 2, 4 }));
        Assert.That(list.ToReverseArray(), Is.EqualTo(new[] { 2, 4 }));
    }

    [Test]
    public void GetAt_InvalidIndex_Throws()
    {
        var list = new DoublyLinkedList();
        list.InsertAtBegin(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => list.GetAt(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => list.GetAt(-1));
    }
}