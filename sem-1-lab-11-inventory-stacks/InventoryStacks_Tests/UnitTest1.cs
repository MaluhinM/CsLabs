using InventoryStacks;

namespace InventoryStacks_Tests;

[TestFixture]
public class ItemStackTests
{
    [Test]
    public void Constructor_ValidData_CreatesStack()
    {
        var stack = new ItemStack("Stone", 25, 999);

        Assert.Multiple(() =>
        {
            Assert.That(stack.ItemName, Is.EqualTo("Stone"));
            Assert.That(stack.Count, Is.EqualTo(25));
            Assert.That(stack.MaxSize, Is.EqualTo(999));
        });
    }

    [Test]
    public void Constructor_NegativeCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack("Stone", -5, 999));
    }

    [Test]
    public void Constructor_EmptyName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ItemStack("   ", 5, 999));
    }

    [Test]
    public void MergeWith_SameItems_ReturnsMergedStack()
    {
        var a = new ItemStack("Stone", 25, 999);
        var b = new ItemStack("Stone", 40, 999);

        var result = a.MergeWith(b);

        Assert.Multiple(() =>
        {
            Assert.That(result.ItemName, Is.EqualTo("Stone"));
            Assert.That(result.Count, Is.EqualTo(65));
        });
    }

    [Test]
    public void MergeWith_DifferentItems_Throws()
    {
        var a = new ItemStack("Stone", 25, 999);
        var b = new ItemStack("Wood", 40, 999);

        Assert.Throws<InvalidOperationException>(() => a.MergeWith(b));
    }

    [Test]
    public void Subtract_ValidAmount_ReturnsReducedStack()
    {
        var a = new ItemStack("Torch", 100, 999);
        var b = new ItemStack("Torch", 30, 999);

        var result = a.Subtract(b);

        Assert.That(result.Count, Is.EqualTo(70));
    }

    [Test]
    public void Subtract_NotEnoughItems_Throws()
    {
        var a = new ItemStack("Torch", 10, 999);
        var b = new ItemStack("Torch", 30, 999);

        Assert.Throws<InvalidOperationException>(() => a.Subtract(b));
    }

    [Test]
    public void Split_Evenly_ReturnsEqualParts()
    {
        var stack = new ItemStack("Torch", 100, 999);

        var parts = stack.Split(4);

        Assert.That(parts, Has.Count.EqualTo(4));
        Assert.That(parts.Select(x => x.Count), Is.All.EqualTo(25));
    }

    [Test]
    public void Split_WithRemainder_DistributesRemainderToFirstStack()
    {
        var stack = new ItemStack("Torch", 10, 999);

        var parts = stack.Split(4);

        Assert.Multiple(() =>
        {
            Assert.That(parts[0].Count, Is.EqualTo(4));
            Assert.That(parts[1].Count, Is.EqualTo(2));
            Assert.That(parts[2].Count, Is.EqualTo(2));
            Assert.That(parts[3].Count, Is.EqualTo(2));
        });
    }

    [Test]
    public void SplitWithOverflow_SplitsByMaxSize()
    {
        var a = new ItemStack("Stone", 700, 999);
        var b = new ItemStack("Stone", 500, 999);

        var result = a.SplitWithOverflow(b);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].Count, Is.EqualTo(999));
            Assert.That(result[1].Count, Is.EqualTo(201));
        });
    }

    [Test]
    public void SplitWithOverflow_DifferentItems_Throws()
    {
        var a = new ItemStack("Stone", 700, 999);
        var b = new ItemStack("Wood", 500, 999);

        Assert.Throws<InvalidOperationException>(() => a.SplitWithOverflow(b));
    }

    [Test]
    public void EqualityMethods_WorkCorrectly()
    {
        var a = new ItemStack("Stone", 50, 999);
        var b = new ItemStack("Stone", 50, 999);
        var c = new ItemStack("Stone", 51, 999);
        var d = new ItemStack("Wood", 50, 999);

        Assert.Multiple(() =>
        {
            Assert.That(a.IsEqual(b), Is.True);
            Assert.That(a.IsNotEqual(b), Is.False);
            Assert.That(a.IsEqual(c), Is.False);
            Assert.That(a.IsEqual(d), Is.False);
            Assert.That(a.IsEqual(null), Is.False);
            Assert.That(a.IsNotEqual(null), Is.True);
        });
    }
}