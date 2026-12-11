using System.Linq;
using NUnit.Framework;
using sem_1_lab_11_inventory_stacks;

namespace sem_1_lab_11_inventory_stacks.Tests;

public class ItemStackTests
{
    [Test]
    public void Constructor_ValidArguments_SetsProperties()
    {
        var stack = new ItemStack("Камень", 25);

        Assert.That(stack.Item, Is.EqualTo("Камень"));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [TestCase("", 10)]
    [TestCase("   ", 10)]
    [TestCase("Камень", 0)]
    [TestCase("Камень", -5)]
    public void Constructor_InvalidArguments_ThrowsArgumentException(string item, int count)
    {
        Assert.Throws<ArgumentException>(() => new ItemStack(item, count));
    }

    [Test]
    public void ToString_ReturnsExpectedFormat()
    {
        var stack = new ItemStack("Факел", 40);
        Assert.That(stack.ToString(), Is.EqualTo("Факел x40"));
    }

    [Test]
    public void Parse_ValidLine_ReturnsItemStack()
    {
        var stack = ItemStack.Parse("Железный слиток|8");

        Assert.That(stack.Item, Is.EqualTo("Железный слиток"));
        Assert.That(stack.Count, Is.EqualTo(8));
    }

    [Test]
    public void AdditionOperator_SameItems_CombinesStacks()
    {
        var a = new ItemStack("Камень", 25);
        var b = new ItemStack("Камень", 40);

        var result = a + b;

        Assert.That(result.Item, Is.EqualTo("Камень"));
        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void AdditionOperator_DifferentItems_ThrowsArgumentException()
    {
        var a = new ItemStack("Камень", 25);
        var b = new ItemStack("Факел", 40);

        Assert.Throws<ArgumentException>(() => { var _ = a + b; });
    }

    [Test]
    public void SubtractionOperator_ValidAmount_ReducesCount()
    {
        var stack = new ItemStack("Факел", 40);

        var result = stack - 15;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Count, Is.EqualTo(25));
    }

    [Test]
    public void SubtractionOperator_ExactCount_ReturnsNull()
    {
        var stack = new ItemStack("Факел", 40);

        var result = stack - 40;

        Assert.That(result, Is.Null);
    }

    [Test]
    public void SubtractionOperator_TwoSameStacks_SubtractsCorrectly()
    {
        var a = new ItemStack("Камень", 50);
        var b = new ItemStack("Камень", 20);

        var result = a - b;

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Count, Is.EqualTo(30));
    }

    [Test]
    public void SubtractionOperator_MoreThanAvailable_ThrowsArgumentException()
    {
        var stack = new ItemStack("Камень", 10);
        Assert.Throws<ArgumentException>(() => { var _ = stack - 15; });
    }

    [Test]
    public void DivisionOperator_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10) / 3;
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void DivisionOperator_EvenSplit_ReturnsEqualStacks()
    {
        var result = new ItemStack("Факел", 100) / 4;
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 25, 25, 25, 25 }));
    }

    [TestCase(1)]
    [TestCase(0)]
    [TestCase(15)]
    public void DivisionOperator_InvalidPartsCount_ThrowsArgumentException(int parts)
    {
        var stack = new ItemStack("Камень", 10);
        Assert.Throws<ArgumentException>(() => { var _ = stack / parts; });
    }

    [Test]
    public void EqualityOperators_AndEquals_CompareByValue()
    {
        var a = new ItemStack("Камень", 25);
        var b = new ItemStack("Камень", 25);
        var c = new ItemStack("Камень", 30);
        ItemStack? nullStack = null;

        Assert.That(a == b, Is.True);
        Assert.That(a != c, Is.True);
        Assert.That(a.Equals(b), Is.True);
        Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        Assert.That(a == nullStack, Is.False);
        Assert.That(nullStack == null, Is.True);
    }
}
