using NUnit.Framework;

namespace CSTest._25_CS_NewFeatures._10_CS14;

#if CS14
// C# 14 features: the 'field' keyword, extension members, null-conditional assignment,
// nameof with unbound generics, simple lambda parameters with modifiers, user-defined compound assignment, partial constructors.
[TestFixture]
public class _01_CS14Features
{
    public class Person
    {
        // 'field' refers to the compiler-generated backing field
        public string Name
        {
            get => field;
            set => field = value?.Trim() ?? throw new ArgumentNullException(nameof(value));
        } = "";

        public int Age
        {
            get;
            set => field = value < 0 ? 0 : value;   // only one accessor customised
        }
    }

    [Test]
    public void TestFieldKeyword()
    {
        var p = new Person { Name = "  Bob ", Age = -5 };
        Assert.That(p.Name, Is.EqualTo("Bob"));
        Assert.That(p.Age, Is.EqualTo(0));
        Assert.Throws<ArgumentNullException>(() => p.Name = null!);
    }

    private class Node { public int Value; public Node? Next; }

    [Test]
    public void TestNullConditionalAssignment()
    {
        Node? node = null;
        node?.Value = 5;                  // no-op when node is null
        Assert.That(node, Is.Null);

        node = new Node();
        node?.Value = 7;
        node?.Value += 1;                 // compound assignment too
        Assert.That(node!.Value, Is.EqualTo(8));
        node.Next?.Value = 1;             // chain: Next is null -> skipped
        Assert.That(node.Next, Is.Null);

        int[]? arr = null;
        arr?[0] = 1;                      // element access as well
    }

    [Test]
    public void TestNameofUnboundGeneric()
    {
        Assert.That(nameof(List<>), Is.EqualTo("List"));
        Assert.That(nameof(Dictionary<,>), Is.EqualTo("Dictionary"));
    }

    delegate bool TryParse<T>(string text, out T result);

    [Test]
    public void TestLambdaParameterModifiers()
    {
        TryParse<int> parse = (text, out result) => int.TryParse(text, out result); // no type needed with 'out'
        Assert.That(parse("12", out var v), Is.True);
        Assert.That(v, Is.EqualTo(12));
    }

    // extension members: instance and static extension properties/methods in an 'extension' block
    [Test]
    public void TestExtensionMembers()
    {
        Assert.That("abc".IsEmptyOrNull, Is.False);
        Assert.That(((string?)null).IsEmptyOrNull, Is.True);
        Assert.That(new[] { 1, 2, 3 }.Second, Is.EqualTo(2));
        Assert.That(int.Twice(4), Is.EqualTo(8));
        Assert.That(int.Zero2, Is.EqualTo(0));      // static extension property
    }

    // user-defined compound assignment operators
    public class Accumulator
    {
        public int Total;
        public static Accumulator operator +(Accumulator a, int x) => new() { Total = a.Total + x };
        public void operator +=(int x) => Total += x; // in place, no new instance
    }

    [Test]
    public void TestUserDefinedCompoundAssignment()
    {
        var acc = new Accumulator();
        var same = acc;
        acc += 5;
        Assert.That(ReferenceEquals(acc, same), Is.True);
        Assert.That(same.Total, Is.EqualTo(5));
    }
}

public static class StringExtensions
{
    extension(string? s)
    {
        public bool IsEmptyOrNull => string.IsNullOrEmpty(s);
    }

    extension<T>(IEnumerable<T> source)
    {
        public T Second => source.Skip(1).First();
    }
}

public static class IntExt
{
    extension(int)
    {
        public static int Twice(int x) => x * 2;
        public static int Zero2 => 0;
    }
}
#endif
