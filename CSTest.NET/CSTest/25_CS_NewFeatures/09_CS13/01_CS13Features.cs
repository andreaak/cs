using NUnit.Framework;
using System.Text;

namespace CSTest._25_CS_NewFeatures._09_CS13;

#if CS13
// C# 13 features that depend only on the compiler (the project targets net8.0):
// params collections (ReadOnlySpan<T>, IEnumerable<T>, List<T>), \e escape, partial properties,
// implicit index access in object initializers, ref locals/unsafe in async methods and iterators,
// overload resolution priority.
// System.Threading.Lock and "allows ref struct" are in 02_CS13Runtime.cs.
[TestFixture]
public class _01_CS13Features
{
    // ---------------- params collections ----------------
    static int SumSpan(params ReadOnlySpan<int> numbers)
    {
        int s = 0;
        foreach (var n in numbers) s += n;
        return s;
    }

    static string Join(params IEnumerable<string> parts) => string.Join("-", parts);
    static int Count(params List<int> items) => items.Count;
    static int ArrayParams(params int[] items) => items.Length; // classic form still works

    [Test]
    public void TestParamsCollections()
    {
        Assert.That(SumSpan(1, 2, 3), Is.EqualTo(6));    // no array allocation: stackalloc-like span
        Assert.That(SumSpan(), Is.EqualTo(0));
        Assert.That(SumSpan(new[] { 4, 5 }), Is.EqualTo(9)); // an existing array is accepted as-is
        Assert.That(Join("a", "b", "c"), Is.EqualTo("a-b-c"));
        Assert.That(Count(1, 2, 3, 4), Is.EqualTo(4));
        Assert.That(ArrayParams(1, 2), Is.EqualTo(2));
    }

    // ---------------- new escape sequence \e ----------------
    [Test]
    public void TestEscapeCharacter()
    {
        string esc = "\e";                       // U+001B, instead of \u001b or \x1b
        Assert.That(esc[0], Is.EqualTo((char)27));
        Assert.That("\e[1mBold\e[0m", Is.EqualTo("\u001b[1mBold\u001b[0m"));
        char c = '\e';
        Assert.That((int)c, Is.EqualTo(0x1B));
    }

    // ---------------- partial properties ----------------
    public partial class Settings
    {
        public partial string Name { get; set; }   // declaration
        public partial int Count { get; }
    }

    public partial class Settings
    {
        private string _name = "default";
        public partial string Name                  // implementation
        {
            get => _name;
            set => _name = value.Trim();
        }
        public partial int Count => _name.Length;
    }

    [Test]
    public void TestPartialProperties()
    {
        var s = new Settings { Name = "  abc  " };
        Assert.That(s.Name, Is.EqualTo("abc"));
        Assert.That(s.Count, Is.EqualTo(3));
    }

    // ---------------- implicit index access in object initializers ----------------
    public class Countdown
    {
        public int[] Numbers { get; } = new int[4];
    }

    [Test]
    public void TestImplicitIndexInInitializer()
    {
        var c = new Countdown
        {
            Numbers =
            {
                [^1] = 0,   // from-the-end index is now allowed in object initializers
                [^2] = 1,
                [^3] = 2,
                [^4] = 3,
            }
        };
        Assert.That(c.Numbers, Is.EqualTo(new[] { 3, 2, 1, 0 }));
    }

    // ---------------- ref locals and unsafe in async / iterator methods ----------------
    static async Task<int> RefLocalBeforeAwaitAsync()
    {
        int sum = 0;
        {
            Span<int> span = stackalloc int[] { 1, 2, 3 };   // ref struct local; must not live across await
            foreach (var x in span) sum += x;
        }
        await Task.Delay(1);
        return sum;
    }

    static IEnumerable<int> IteratorWithSpan()
    {
        {
            ReadOnlySpan<int> span = [10, 20];      // allowed in iterators when not alive across a yield
            int total = 0;
            foreach (var x in span) total += x;
            yield return total;
        }
        yield return -1;
    }

    [Test]
    public async Task TestRefStructsInAsyncAndIterators()
    {
        Assert.That(await RefLocalBeforeAwaitAsync(), Is.EqualTo(6));
        Assert.That(IteratorWithSpan(), Is.EqualTo(new[] { 30, -1 }));
    }

    // ---------------- overload resolution priority ----------------
    // The attribute is declared by the BCL in .NET 9; the compiler matches it by name, so a local copy works on net8.
    public static class Overloads
    {
        public static string Pick(IEnumerable<int> values) => "enumerable";

        [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
        public static string Pick(ReadOnlySpan<int> values) => "span";
    }

    [Test]
    public void TestOverloadResolutionPriority()
    {
        int[] data = [1, 2, 3];
        Assert.That(Overloads.Pick(data), Is.EqualTo("span")); // higher priority wins over better conversion
        Assert.That(Overloads.Pick(new List<int>(data)), Is.EqualTo("enumerable"));
    }

    // ---------------- raw UTF-8 / escape combination as sanity check ----------------
    [Test]
    public void TestEscapeInUtf8()
    {
        Assert.That(Encoding.UTF8.GetBytes("\e"), Is.EqualTo(new byte[] { 0x1B }));
    }
}
#endif

