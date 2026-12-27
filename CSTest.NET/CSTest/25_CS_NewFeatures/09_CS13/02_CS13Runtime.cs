using NUnit.Framework;

namespace CSTest._25_CS_NewFeatures._09_CS13;

#if CS13
// C# 13 / .NET 9 features that require the new runtime: System.Threading.Lock and 'allows ref struct'.
[TestFixture]
public class _02_CS13Runtime
{
    private readonly Lock _lock = new();   // dedicated lock type, faster than lock(object)
    private int _counter;

    [Test]
    public void TestLockType()
    {
        Parallel.For(0, 1000, _ =>
        {
            lock (_lock)                   // compiler emits Lock.EnterScope() instead of Monitor
            {
                _counter++;
            }
        });
        Assert.That(_counter, Is.EqualTo(1000));
    }

    [Test]
    public void TestLockScopeAndState()
    {
        Assert.That(_lock.IsHeldByCurrentThread, Is.False);
        using (_lock.EnterScope())          // explicit scope, disposable ref struct
        {
            Assert.That(_lock.IsHeldByCurrentThread, Is.True);
            Assert.That(_lock.TryEnter(), Is.True);   // re-entrant
            _lock.Exit();
        }
        Assert.That(_lock.IsHeldByCurrentThread, Is.False);
    }

    // 'allows ref struct' anti-constraint: a generic parameter may be instantiated with a ref struct.
    interface ISizeOf<T> where T : allows ref struct
    {
        static abstract int Size(T value);
    }

    private sealed class SpanSize : ISizeOf<ReadOnlySpan<int>>
    {
        public static int Size(ReadOnlySpan<int> value) => value.Length;
    }

    static int Measure<TSelf, T>(T value) where TSelf : ISizeOf<T> where T : allows ref struct
        => TSelf.Size(value);

    [Test]
    public void TestAllowsRefStruct()
    {
        ReadOnlySpan<int> span = [1, 2, 3];
        Assert.That(Measure<SpanSize, ReadOnlySpan<int>>(span), Is.EqualTo(3));

        // Built-in delegates/APIs use it too: Func<T> and Action<T> accept spans
        Action<ReadOnlySpan<int>> a = s => Assert.That(s.Length, Is.EqualTo(2));
        a([4, 5]);
    }

    [Test]
    public void TestNewNet9Apis()
    {
        Assert.That(Guid.CreateVersion7().Version, Is.EqualTo(7));  // time-ordered GUIDs
        var d = new System.Collections.Generic.OrderedDictionary<string, int> { ["b"] = 2, ["a"] = 1 };
        Assert.That(d.GetAt(0).Key, Is.EqualTo("b"));              // insertion order preserved

        var items = new[] { "a", "b", "a" };
        Assert.That(items.CountBy(x => x).OrderBy(x => x.Key), Is.EqualTo(new[] { KeyValuePair.Create("a", 2), KeyValuePair.Create("b", 1) }));
        Assert.That(items.Index().Select(t => t.Index), Is.EqualTo(new[] { 0, 1, 2 }));
    }
}
#endif
