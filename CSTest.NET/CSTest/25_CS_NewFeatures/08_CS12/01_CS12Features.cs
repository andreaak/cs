using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Point3 = (int X, int Y, int Z);        // C# 12: alias for any type (tuples)
using IntList = System.Collections.Generic.List<int>;
using unsafe BytePtr = byte*;                 // C# 12: alias for pointer types (needs unsafe)

namespace CSTest._25_CS_NewFeatures._08_CS12;

#if CS12
// C# 12 features: primary constructors for classes/structs, collection expressions (+ spread, CollectionBuilder),
// inline arrays, ref readonly parameters, default lambda parameters, alias any type, [Experimental].
[TestFixture]
public class _01_CS12Features
{
    // ---------------- Primary constructors ----------------
    public class Counter(int start, string name)
    {
        private int _value = start;                  // parameter used in initializer
        public string Name { get; } = name;          // parameter used to initialise a property
        public int Next() => _value++ + step;        // parameter captured as hidden field
        private readonly int step = start * 0;       // 0
    }

    public struct Vector2D(double x, double y)
    {
        public double X { get; set; } = x;           // not readonly by default
        public double Y { get; set; } = y;
        public readonly double Length => Math.Sqrt(X * X + Y * Y);
    }

    public class Base(int id) { public int Id { get; } = id; }
    public class Derived(int id, string label) : Base(id)  // pass to base constructor
    {
        public string Label => label;
    }

    public class Service(IList<string> log)
    {
        public void Do(string s) => log.Add(s);      // captured parameter (mutable!)
        public Service(int dummy) : this(new List<string>()) { } // other ctors must call the primary one
    }

    [Test]
    public void TestPrimaryConstructors()
    {
        var c = new Counter(5, "c");
        Assert.That(c.Name, Is.EqualTo("c"));
        Assert.That(c.Next(), Is.EqualTo(5));
        Assert.That(c.Next(), Is.EqualTo(6));

        Assert.That(new Vector2D(3, 4).Length, Is.EqualTo(5));

        var d = new Derived(1, "x");
        Assert.That((d.Id, d.Label), Is.EqualTo((1, "x")));

        var log = new List<string>();
        new Service(log).Do("hello");
        Assert.That(log, Is.EqualTo(new[] { "hello" }));
    }

    // ---------------- Collection expressions ----------------
    [Test]
    public void TestCollectionExpressions()
    {
        int[] array = [1, 2, 3];
        List<int> list = [1, 2, 3];
        Span<int> span = [1, 2, 3];
        ReadOnlySpan<int> rospan = [4, 5];
        IEnumerable<int> seq = [1, 2];
        IReadOnlyList<int> roList = [1, 2, 3];
        HashSet<string> set = ["a", "b", "a"];
        int[][] jagged = [[1], [2, 3], []];
        int[] empty = [];

        Assert.That(array, Is.EqualTo(list));
        Assert.That(span.ToArray(), Is.EqualTo(array));
        Assert.That(rospan.Length, Is.EqualTo(2));
        Assert.That(seq, Is.EqualTo(new[] { 1, 2 }));
        Assert.That(roList.Count, Is.EqualTo(3));
        Assert.That(set, Has.Count.EqualTo(2));
        Assert.That(jagged[1], Is.EqualTo(new[] { 2, 3 }));
        Assert.That(empty, Is.Empty);
    }

    [Test]
    public void TestSpreadElement()
    {
        int[] a = [1, 2, 3];
        int[] b = [4, 5];
        int[] all = [.. a, 0, .. b];                  // spread element
        Assert.That(all, Is.EqualTo(new[] { 1, 2, 3, 0, 4, 5 }));

        List<string> names = ["x", .. new[] { "y", "z" }.Select(s => s.ToUpper())];
        Assert.That(names, Is.EqualTo(new[] { "x", "Y", "Z" }));

        int[][] rows = [[1, 2], [3], [4, 5]];
        int[] flat = [.. rows.SelectMany(r => r)];
        Assert.That(flat, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    static int Total(IEnumerable<int> numbers) => numbers.Sum();

    [Test]
    public void TestCollectionExpressionAsArgument()
    {
        Assert.That(Total([1, 2, 3]), Is.EqualTo(6));
        var conditional = true ? (int[])[1] : [2, 3];
        Assert.That(conditional, Has.Length.EqualTo(1));
    }

    [CollectionBuilder(typeof(NameBagBuilder), nameof(NameBagBuilder.Create))]
    public class NameBag : IEnumerable<string>
    {
        private readonly List<string> _items;
        public NameBag(IEnumerable<string> items) { _items = items.ToList(); }
        public IEnumerator<string> GetEnumerator() => _items.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static class NameBagBuilder
    {
        public static NameBag Create(ReadOnlySpan<string> items) => new(items.ToArray());
    }

    [Test]
    public void TestCollectionBuilderAttribute()
    {
        NameBag bag = ["a", "b"];                     // custom collection type via [CollectionBuilder]
        Assert.That(bag, Is.EqualTo(new[] { "a", "b" }));
    }

    // ---------------- Inline arrays ----------------
    [InlineArray(4)]
    public struct Buffer4
    {
        private int _element0;
    }

    [Test]
    public void TestInlineArray()
    {
        var buffer = new Buffer4();
        for (int i = 0; i < 4; i++) buffer[i] = i * 10;

        Assert.That(buffer[3], Is.EqualTo(30));
        int sum = 0;
        foreach (var v in buffer) sum += v;           // foreach is supported
        Assert.That(sum, Is.EqualTo(60));

        Span<int> span = buffer;                      // implicit conversion to Span<T>
        span[0] = 99;
        Assert.That(buffer[0], Is.EqualTo(99));
        Assert.That(((ReadOnlySpan<int>)buffer).Length, Is.EqualTo(4));
    }

    // ---------------- ref readonly parameters ----------------
    static int ReadOnlyRef(ref readonly int value) => value * 2;
    static int InParam(in int value) => value * 2;

    [Test]
    public void TestRefReadonlyParameters()
    {
        int x = 21;
        Assert.That(ReadOnlyRef(ref x), Is.EqualTo(42));    // call with ref
        Assert.That(ReadOnlyRef(in x), Is.EqualTo(42));     // or with in
        Assert.That(InParam(x), Is.EqualTo(42));            // 'in' may be called without modifier
        // ReadOnlyRef(x) would produce a warning: ref readonly requires ref/in at the call site
    }

    // ---------------- default lambda parameters ----------------
    [Test]
    public void TestDefaultLambdaParameters()
    {
        var increment = (int value, int step = 1) => value + step;
        Assert.That(increment(1), Is.EqualTo(2));
        Assert.That(increment(1, 5), Is.EqualTo(6));

        var greet = (string name = "world") => $"hi {name}";
        Assert.That(greet(), Is.EqualTo("hi world"));

        var sum = (params int[] numbers) => numbers.Sum(); // params in lambdas
        Assert.That(sum(1, 2, 3), Is.EqualTo(6));
    }

    // ---------------- alias any type ----------------
    private static Point3 Origin() => (0, 0, 0);

    [Test]
    public void TestAliasAnyType()
    {
        Point3 p = (1, 2, 3);
        Assert.That(p.Z, Is.EqualTo(3));
        Assert.That(Origin(), Is.EqualTo((0, 0, 0)));

        IntList list = [1, 2];
        Assert.That(list, Has.Count.EqualTo(2));
    }

    private static unsafe int FirstByte(BytePtr ptr) => *ptr;

    [Test]
    public unsafe void TestAliasPointer()
    {
        byte[] data = [42, 1];
        fixed (byte* p = data)
        {
            Assert.That(FirstByte(p), Is.EqualTo(42));
        }
    }

    // ---------------- ExperimentalAttribute ----------------
    [Experimental("CSTEST001")]
    public static class ExperimentalApi
    {
        public static string Name => "preview";
    }

    [Test]
    public void TestExperimentalAttribute()
    {
#pragma warning disable CSTEST001 // usage of an [Experimental] API raises a diagnostic unless suppressed
        Assert.That(ExperimentalApi.Name, Is.EqualTo("preview"));
#pragma warning restore CSTEST001
    }
}
#endif
