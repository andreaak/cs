using NUnit.Framework;
using System.Text;

namespace CSTest._11_Input_Output;

// System.IO: Path, Directory, File, streams, async file handling, binary streams.
[TestFixture]
public class _01_FileSystemTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "cstest_io_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    [Test]
    public void TestPath()
    {
        string p = Path.Combine("a", "b", "file.tar.gz");
        Assert.That(Path.GetFileName(p), Is.EqualTo("file.tar.gz"));
        Assert.That(Path.GetExtension(p), Is.EqualTo(".gz"));
        Assert.That(Path.GetFileNameWithoutExtension(p), Is.EqualTo("file.tar"));
        Assert.That(Path.GetDirectoryName(p), Is.EqualTo(Path.Combine("a", "b")));
        Assert.That(Path.ChangeExtension("x.txt", ".md"), Is.EqualTo("x.md"));
        Assert.That(Path.IsPathRooted(_root), Is.True);
        Assert.That(Path.IsPathRooted(p), Is.False);
    }

    [Test]
    public void TestDirectories()
    {
        string sub = Path.Combine(_root, "a", "b");
        Assert.That(Directory.Exists(sub), Is.False);
        Directory.CreateDirectory(sub);                 // creates the whole chain
        Assert.That(Directory.Exists(sub), Is.True);

        File.WriteAllText(Path.Combine(sub, "f.txt"), "x");
        Assert.That(Directory.GetFiles(_root, "*.txt", SearchOption.AllDirectories), Has.Length.EqualTo(1));
        Assert.That(Directory.GetDirectories(_root), Has.Length.EqualTo(1));
        Assert.That(Directory.EnumerateFileSystemEntries(_root, "*", SearchOption.AllDirectories).Count(), Is.EqualTo(3));

        Assert.Throws<IOException>(() => Directory.Delete(Path.Combine(_root, "a"))); // not empty
        Directory.Delete(Path.Combine(_root, "a"), true);
        Assert.That(Directory.Exists(Path.Combine(_root, "a")), Is.False);
    }

    [Test]
    public void TestCurrentDirectory()
    {
        string old = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(_root);
            Assert.That(Path.GetFullPath("x.txt"), Is.EqualTo(Path.Combine(Path.GetFullPath(_root), "x.txt")));
        }
        finally { Directory.SetCurrentDirectory(old); }
    }

    [Test]
    public void TestFileClass()
    {
        string f = Path.Combine(_root, "a.txt");
        File.WriteAllText(f, "line1\nline2");
        File.AppendAllText(f, "\nline3");
        Assert.That(File.ReadAllLines(f), Is.EqualTo(new[] { "line1", "line2", "line3" }));
        Assert.That(File.ReadLines(f).Count(), Is.EqualTo(3));

        File.WriteAllLines(f, ["x", "y"]);
        Assert.That(File.ReadAllText(f).Replace("\r", ""), Is.EqualTo("x\ny\n"));

        string copy = Path.Combine(_root, "b.txt");
        File.Copy(f, copy);
        Assert.Throws<IOException>(() => File.Copy(f, copy));       // exists
        File.Copy(f, copy, overwrite: true);

        string moved = Path.Combine(_root, "c.txt");
        File.Move(copy, moved);
        Assert.That(File.Exists(copy), Is.False);
        Assert.That(File.Exists(moved), Is.True);

        File.Delete(moved);
        File.Delete(moved); // deleting a missing file does not throw
        Assert.That(new FileInfo(f).Length, Is.GreaterThan(0));
        Assert.Throws<FileNotFoundException>(() => File.ReadAllText(moved));
    }

    [Test]
    public void TestStreams()
    {
        string f = Path.Combine(_root, "s.txt");
        using (var writer = new StreamWriter(f, append: false, Encoding.UTF8))
        {
            writer.WriteLine("hello");
            writer.Write("wor");
            writer.Write("ld");
        }

        using (var reader = new StreamReader(f))
        {
            Assert.That(reader.ReadLine(), Is.EqualTo("hello"));
            Assert.That(reader.EndOfStream, Is.False);
            Assert.That(reader.ReadToEnd(), Is.EqualTo("world"));
            Assert.That(reader.EndOfStream, Is.True);
        }

        using var fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read);
        Assert.That(fs.CanSeek, Is.True);
        fs.Seek(-5, SeekOrigin.End);
        var buffer = new byte[5];
        Assert.That(fs.Read(buffer, 0, 5), Is.EqualTo(5));
        Assert.That(Encoding.UTF8.GetString(buffer), Is.EqualTo("world"));
    }

    [Test]
    public void TestMemoryStreamAndStringReaders()
    {
        using var ms = new MemoryStream();
        using (var sw = new StreamWriter(ms, leaveOpen: true)) sw.Write("abc");
        ms.Position = 0;
        Assert.That(new StreamReader(ms).ReadToEnd(), Is.EqualTo("abc"));

        var sb = new StringBuilder();
        using (var stringWriter = new StringWriter(sb)) stringWriter.Write("x{0}", 1);
        Assert.That(sb.ToString(), Is.EqualTo("x1"));
        Assert.That(new StringReader("a\nb").ReadLine(), Is.EqualTo("a"));
    }

    [Test]
    public async Task TestAsyncFileHandling()
    {
        string f = Path.Combine(_root, "async.txt");
        await File.WriteAllTextAsync(f, "one\ntwo");
        await File.AppendAllTextAsync(f, "\nthree");
        string[] lines = await File.ReadAllLinesAsync(f);
        Assert.That(lines, Has.Length.EqualTo(3));

        var collected = new List<string>();
        using (var reader = new StreamReader(f))
        {
            string? line;
            while ((line = await reader.ReadLineAsync()) != null) collected.Add(line);
        }
        Assert.That(collected, Is.EqualTo(lines));

        await using (var writer = new StreamWriter(f))      // IAsyncDisposable
            await writer.WriteAsync("replaced");
        Assert.That(await File.ReadAllTextAsync(f), Is.EqualTo("replaced"));

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.CatchAsync<OperationCanceledException>(async () => await File.ReadAllTextAsync(f, cts.Token));
    }

    [Test]
    public void TestBinaryStreams()
    {
        string f = Path.Combine(_root, "data.bin");
        using (var bw = new BinaryWriter(File.Open(f, FileMode.Create)))
        {
            bw.Write(42);
            bw.Write(3.5);
            bw.Write("text");
            bw.Write(true);
        }

        using (var br = new BinaryReader(File.Open(f, FileMode.Open)))
        {
        Assert.That(br.ReadInt32(), Is.EqualTo(42));
        Assert.That(br.ReadDouble(), Is.EqualTo(3.5));
        Assert.That(br.ReadString(), Is.EqualTo("text"));
        Assert.That(br.ReadBoolean(), Is.True);
        Assert.That(br.BaseStream.Position, Is.EqualTo(br.BaseStream.Length));
        }

        File.WriteAllBytes(f, [1, 2, 3]);
        Assert.That(File.ReadAllBytes(f), Is.EqualTo(new byte[] { 1, 2, 3 }));
    }

    [Test]
    public void TestFileInfoAndDirectoryInfo()
    {
        var dir = new DirectoryInfo(Path.Combine(_root, "d"));
        dir.Create();
        var file = new FileInfo(Path.Combine(dir.FullName, "x.log"));
        File.WriteAllText(file.FullName, "abc");
        file.Refresh();

        Assert.That(file.Exists, Is.True);
        Assert.That(file.Length, Is.EqualTo(3));
        Assert.That(file.Extension, Is.EqualTo(".log"));
        Assert.That(file.Directory!.Name, Is.EqualTo("d"));
        Assert.That(dir.GetFiles().Select(x => x.Name), Is.EqualTo(new[] { "x.log" }));
        Assert.That(file.CreationTimeUtc, Is.EqualTo(DateTime.UtcNow).Within(TimeSpan.FromMinutes(1)));
    }
}
