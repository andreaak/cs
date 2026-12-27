using NUnit.Framework;
using System.Runtime.CompilerServices;

namespace CSTest._25_CS_NewFeatures._06_CS10;

#if CS10
// C# 10 features: const interpolated strings, extended property patterns, lambda improvements,
// struct improvements (field initializers, parameterless ctor, with), record struct, CallerArgumentExpression,
// mixed declaration/assignment in deconstruction, global using.
[TestFixture]
public class _02_CS10Features
{
    private const string Name = "World";
    private const string Greeting = $"Hello, {Name}!"; // constant interpolated string (only const string args)

    [Test]
    public void TestConstInterpolatedString() => Assert.That(Greeting, Is.EqualTo("Hello, World!"));

    [Test]
    public void TestGlobalUsingAlias()
    {
        // Stopwatch alias is declared once in GlobalUsings.cs
        Stopwatch sw = Stopwatch.StartNew();
        sw.Stop();
        Assert.That(sw.ElapsedTicks, Is.GreaterThanOrEqualTo(0));
    }

    private class Address { public string City { get; init; } = ""; }
    private class Person { public string Name { get; init; } = ""; public Address? Address { get; init; } }

    [Test]
    public void TestExtendedPropertyPatterns()
    {
        var p = new Person { Name = "Ann", Address = new Address { City = "Berlin" } };

        // C# 8:  { Address: { City: "Berlin" } }
        // C# 10: { Address.City: "Berlin" }
        Assert.That(p is { Address.City: "Berlin" }, Is.True);
        Assert.That(p is { Address.City: "Paris" }, Is.False);
        Assert.That(new Person() is { Address.City: "Berlin" }, Is.False); // null-safe
    }

    [Test]
    public void TestLambdaNaturalType()
    {
        var parse = (string s) => int.Parse(s);              // natural type Func<string,int>
        var hello = () => "hi";                              // Func<string>
        var inferredReturn = object (bool b) => b ? 1 : "s"; // explicit return type
        Assert.That(parse("42"), Is.EqualTo(42));
        Assert.That(hello(), Is.EqualTo("hi"));
        Assert.That(inferredReturn(false), Is.EqualTo("s"));
        Assert.That(parse.GetType(), Is.EqualTo(typeof(Func<string, int>)));
    }

    [Test]
    public void TestLambdaAttributes()
    {
        var f = [Obsolete("demo")] (int x) => x * 2;
        Assert.That(f.Method.GetCustomAttributes(typeof(ObsoleteAttribute), false), Has.Length.EqualTo(1));
    }

    [Test]
    public void TestMethodGroupNaturalType()
    {
        var read = Console.ReadLine; // Func<string?>
        Assert.That(read.GetType(), Is.EqualTo(typeof(Func<string?>)));
    }

    public struct Point
    {
        public int X { get; init; } = 1; // field/property initializers in structs
        public int Y { get; init; }
        public Point() { Y = 2; }        // explicit parameterless ctor
    }

    [Test]
    public void TestStructParameterlessCtor()
    {
        var p = new Point();
        Assert.That((p.X, p.Y), Is.EqualTo((1, 2)));
        Assert.That(default(Point).X, Is.EqualTo(0)); // default bypasses the ctor
    }

    [Test]
    public void TestWithOnStructAndAnonymousType()
    {
        var p2 = new Point() with { Y = 10 };
        Assert.That(p2.Y, Is.EqualTo(10));

        var anon = new { A = 1, B = "x" };
        var anon2 = anon with { B = "y" };
        Assert.That(anon2, Is.EqualTo(new { A = 1, B = "y" }));
    }

    public record struct Coord(int X, int Y);
    public readonly record struct ReadOnlyCoord(int X, int Y);
    public record Base(int Id)
    {
        public sealed override string ToString() => $"Base#{Id}"; // sealed ToString in records
    }
    public record Derived(int Id, string Extra) : Base(Id);

    [Test]
    public void TestRecordStruct()
    {
        var c = new Coord(1, 2);
        c.X = 5; // mutable positional properties
        Assert.That(c, Is.EqualTo(new Coord(5, 2)));
        Assert.That(new ReadOnlyCoord(1, 2) with { Y = 3 }, Is.EqualTo(new ReadOnlyCoord(1, 3)));
        Assert.That(new Derived(7, "e").ToString(), Is.EqualTo("Base#7"));
    }

    private static string Describe(bool condition, [CallerArgumentExpression(nameof(condition))] string? expr = null)
        => expr!;

    [Test]
    public void TestCallerArgumentExpression()
    {
        int a = 1, b = 2;
        Assert.That(Describe(a < b), Is.EqualTo("a < b"));
    }

    [Test]
    public void TestMixedDeconstruction()
    {
        int x = 0;
        (x, int y) = (1, 2); // assignment + declaration in the same deconstruction
        Assert.That((x, y), Is.EqualTo((1, 2)));
    }

    [Test]
    public void TestImprovedDefiniteAssignment()
    {
        string? s = "abc";
        int length;
        if (s?.Length is int l) length = l; else length = -1;
        Assert.That(length, Is.EqualTo(3));
    }
}
#endif
