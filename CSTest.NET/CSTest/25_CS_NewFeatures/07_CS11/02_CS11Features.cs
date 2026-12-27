using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection;
using System.Text;

namespace CSTest._25_CS_NewFeatures._07_CS11;

#if CS11
// C# 11 features: raw string literals, UTF-8 literals, list patterns, generic math / static abstract members,
// checked user-defined operators, >>> operator, newlines in interpolations, file-local types, generic attributes,
// auto-default structs, pattern matching Span<char>, extended nameof, ref fields/scoped, required + SetsRequiredMembers.
[TestFixture]
public class _02_CS11Features
{
    [Test]
    public void TestRawStringLiterals()
    {
        string json = """
            {
                "name": "Joe",
                "quote": "He said \"hi\""
            }
            """; // closing quotes define the indentation to be removed
        Assert.That(json, Does.StartWith("{"));
        Assert.That(json, Does.Contain("\\\"hi\\\""));  // no escape processing

        string path = """C:\temp\file.txt""";
        Assert.That(path, Is.EqualTo(@"C:\temp\file.txt"));

        string with3 = """"A string with """ inside"""";
        Assert.That(with3, Is.EqualTo("A string with \"\"\" inside"));

        int x = 5;
        string interpolated = $$"""{"x": {{x}}}"""; // $$ => {{ }} is interpolation, single { } literal
        Assert.That(interpolated, Is.EqualTo("{\"x\": 5}"));
    }

    [Test]
    public void TestUtf8Literals()
    {
        ReadOnlySpan<byte> utf8 = "héllo"u8;
        Assert.That(utf8.Length, Is.EqualTo(6)); // é takes 2 bytes
        Assert.That(Encoding.UTF8.GetString(utf8), Is.EqualTo("héllo"));
        byte[] array = "abc"u8.ToArray();
        Assert.That(array, Is.EqualTo(new byte[] { 97, 98, 99 }));
    }

    [Test]
    public void TestListPatterns()
    {
        int[] numbers = { 1, 2, 3 };
        Assert.That(numbers is [1, 2, 3], Is.True);
        Assert.That(numbers is [1, _, 3], Is.True);
        Assert.That(numbers is [1, ..], Is.True);                       // slice pattern
        Assert.That(numbers is [.., 3], Is.True);
        Assert.That(numbers is [_, > 1, ..], Is.True);                  // nested patterns
        Assert.That(numbers is [], Is.False);
        Assert.That(numbers is [var first, .. var rest] && first == 1 && rest.Length == 2, Is.True);

        static string Describe(int[] a) => a switch
        {
            [] => "empty",
            [var one] => $"one:{one}",
            [var f, .., var l] => $"{f}..{l}",
        };
        Assert.That(Describe(new int[0]), Is.EqualTo("empty"));
        Assert.That(Describe(new[] { 9 }), Is.EqualTo("one:9"));
        Assert.That(Describe(new[] { 1, 2, 3, 4 }), Is.EqualTo("1..4"));
    }

    [Test]
    public void TestSpanPatternMatchingWithConstantString()
    {
        ReadOnlySpan<char> span = "abc".AsSpan();
        Assert.That(span is "abc", Is.True);
        string result = span switch { "abc" => "match", _ => "no" };
        Assert.That(result, Is.EqualTo("match"));
    }

    [Test]
    public void TestNewlinesInInterpolations()
    {
        int a = 3;
        string s = $"Result: {
            a switch
            {
                > 2 => "big",
                _ => "small"
            }
        }";
        Assert.That(s, Is.EqualTo("Result: big"));
    }

    [Test]
    public void TestUnsignedRightShift()
    {
        int x = -8;
        Assert.That(x >> 1, Is.EqualTo(-4));                // arithmetic shift
        Assert.That(x >>> 1, Is.EqualTo(int.MaxValue - 3)); // logical shift, no cast to uint required
        Assert.That(x >>> 28, Is.EqualTo(15));
    }

    // ---------------- Generic math: static abstract / virtual members in interfaces ----------------
    public interface IShape<TSelf> where TSelf : IShape<TSelf>
    {
        static abstract string Kind { get; }
        static abstract TSelf Create(double size);
        static virtual string Describe() => $"A {TSelf.Kind}";   // static virtual with default implementation
        double Area { get; }
    }

    public readonly struct Square : IShape<Square>
    {
        private readonly double _s;
        private Square(double s) => _s = s;
        public static string Kind => "square";
        public static Square Create(double size) => new(size);
        public double Area => _s * _s;
    }

    public readonly struct Circle : IShape<Circle>
    {
        private readonly double _r;
        private Circle(double r) => _r = r;
        public static string Kind => "circle";
        public static Circle Create(double size) => new(size);
        public static string Describe() => "A round circle"; // overrides the default
        public double Area => Math.PI * _r * _r;
    }

    private static double AreaOf<T>(double size) where T : IShape<T> => T.Create(size).Area;
    private static string DescribeOf<T>() where T : IShape<T> => T.Describe();

    [Test]
    public void TestStaticAbstractMembers()
    {
        Assert.That(AreaOf<Square>(3), Is.EqualTo(9));
        Assert.That(AreaOf<Circle>(1), Is.EqualTo(Math.PI).Within(1e-9));
        Assert.That(DescribeOf<Square>(), Is.EqualTo("A square"));
        Assert.That(DescribeOf<Circle>(), Is.EqualTo("A round circle"));
    }

    private static T Sum<T>(IEnumerable<T> values) where T : INumber<T>
    {
        T sum = T.Zero;
        foreach (var v in values) sum += v;
        return sum;
    }

    private static T Average<T>(IReadOnlyCollection<T> values) where T : INumber<T>
        => Sum(values) / T.CreateChecked(values.Count);

    private static T ParseAs<T>(string s) where T : IParsable<T> => T.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

    [Test]
    public void TestGenericMath()
    {
        Assert.That(Sum(new[] { 1, 2, 3 }), Is.EqualTo(6));
        Assert.That(Sum(new[] { 1.5, 2.5 }), Is.EqualTo(4.0));
        Assert.That(Sum(new[] { 1m, 2m }), Is.EqualTo(3m));
        Assert.That(Average(new[] { 1, 2, 3, 4 }), Is.EqualTo(2)); // integer division
        Assert.That(Average(new[] { 1.0, 2.0 }), Is.EqualTo(1.5));
        Assert.That(ParseAs<int>("12"), Is.EqualTo(12));
        Assert.That(ParseAs<double>("1.5"), Is.EqualTo(1.5));
        Assert.That(BigInteger.Pow(2, 70), Is.EqualTo(BigInteger.One << 70));
    }

    // ---------------- Checked user-defined operators ----------------
    public readonly record struct Money(int Cents)
    {
        public static Money operator +(Money a, Money b) => new(unchecked(a.Cents + b.Cents));
        public static Money operator checked +(Money a, Money b) => new(checked(a.Cents + b.Cents));
    }

    [Test]
    public void TestCheckedOperators()
    {
        var big = new Money(int.MaxValue);
        var one = new Money(1);
        Assert.That(unchecked(big + one).Cents, Is.EqualTo(int.MinValue));
        Assert.Throws<OverflowException>(() => { var _ = checked(big + one); });
    }

    // ---------------- file-local types ----------------
    [Test]
    public void TestFileLocalTypes()
    {
        // 'file' types are only visible within this file
        Assert.That(new FileOnlyHelper().Value, Is.EqualTo("file-only"));
    }

    // ---------------- Generic attributes ----------------
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class TypedAttribute<T> : Attribute { public Type Type => typeof(T); }

    [Typed<string>]
    private static void Annotated() { }

    [Test]
    public void TestGenericAttribute()
    {
        var method = typeof(_02_CS11Features).GetMethod(nameof(Annotated), BindingFlags.NonPublic | BindingFlags.Static)!;
        var attr = (TypedAttribute<string>)Attribute.GetCustomAttribute(method, typeof(TypedAttribute<string>))!;
        Assert.That(attr.Type, Is.EqualTo(typeof(string)));
    }

    // ---------------- auto-default structs ----------------
    public struct AutoDefault
    {
        public int Value;
        public string? Text;
        public AutoDefault(int value) { Value = value; /* Text is auto-initialized to default in C# 11 */ }
    }

    [Test]
    public void TestAutoDefaultStructs()
    {
        var s = new AutoDefault(5);
        Assert.That(s.Text, Is.Null);
        Assert.That(s.Value, Is.EqualTo(5));
    }

    // ---------------- extended nameof scope ----------------
    [AttributeUsage(AttributeTargets.Method)]
    private sealed class ParamNameAttribute : Attribute
    {
        public ParamNameAttribute(string name) { Name = name; }
        public string Name { get; }
    }

    [ParamName(nameof(parameter))] // parameter names are in scope in attributes of the method (C# 11)
    private static void WithParam(int parameter) { }

    [Test]
    public void TestNameofParameterInAttribute()
    {
        var m = typeof(_02_CS11Features).GetMethod(nameof(WithParam), BindingFlags.NonPublic | BindingFlags.Static)!;
        var attr = (ParamNameAttribute)Attribute.GetCustomAttribute(m, typeof(ParamNameAttribute))!;
        Assert.That(attr.Name, Is.EqualTo("parameter"));
    }

    // ---------------- ref fields and scoped ----------------
    private ref struct RefCounter
    {
        private ref int _value; // ref field (C# 11, .NET 7+)
        public RefCounter(ref int value) { _value = ref value; }
        public void Increment() => _value++;
    }

    private static int SumScoped(scoped ReadOnlySpan<int> data)
    {
        int s = 0;
        foreach (var d in data) s += d;
        return s;
    }

    [Test]
    public void TestRefFieldsAndScoped()
    {
        int counter = 0;
        var rc = new RefCounter(ref counter);
        rc.Increment(); rc.Increment();
        Assert.That(counter, Is.EqualTo(2));

        Span<int> stack = stackalloc int[] { 1, 2, 3 };
        Assert.That(SumScoped(stack), Is.EqualTo(6));
    }

    // ---------------- required members + SetsRequiredMembers ----------------
    public class Employee
    {
        public required string Name { get; init; }
        public required int Age { get; init; }

        public Employee() { }

        [SetsRequiredMembers]
        public Employee(string name, int age) { Name = name; Age = age; }
    }

    [Test]
    public void TestRequiredMembers()
    {
        var e1 = new Employee { Name = "A", Age = 1 };
        var e2 = new Employee("B", 2); // no initializer needed
        Assert.That((e1.Name, e2.Age), Is.EqualTo(("A", 2)));
    }

    // ---------------- native-sized integers == IntPtr/UIntPtr ----------------
    [Test]
    public void TestNativeIntAreIntPtr()
    {
        nint a = 5;
        IntPtr b = a; // nint is an alias of System.IntPtr
        Assert.That(b, Is.EqualTo((IntPtr)5));
        Assert.That(typeof(nint), Is.EqualTo(typeof(IntPtr)));
    }
}

file class FileOnlyHelper
{
    public string Value => "file-only";
}
#endif
