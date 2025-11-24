namespace Prototype.Tests;

public class FileCloningTests
{
    [Fact]
    public void File_Clone_CreatesNewInstance()
    {
        var original = new File
        {
            Name = "test.txt",
            Size = 100,
            CreatedDate = new DateTime(2025, 1, 1)
        };

        var clone = original.Clone();

        Assert.NotNull(clone);
        Assert.NotSame(original, clone);
        Assert.Equal(original.Name, clone.Name);
        Assert.Equal(original.Size, clone.Size);
        Assert.Equal(original.CreatedDate, clone.CreatedDate);
    }

    [Fact]
    public void File_Clone_IsIndependent()
    {
        var original = new File { Name = "original.txt", Size = 100 };
        var clone = original.Clone();

        original.Name = "modified.txt";
        original.Size = 200;

        Assert.Equal("original.txt", clone.Name);
        Assert.Equal(100, clone.Size);
    }

    [Fact]
    public void PdfDocument_Clone_CreatesNewInstanceWithCorrectType()
    {
        var original = new PdfDocument
        {
            Name = "test.pdf",
            Size = 200,
            CreatedDate = new DateTime(2025, 1, 1),
            Author = "Test Author",
            Pages = 5,
            IsSearchable = true,
            Version = "2.0"
        };

        var clone = original.Clone();

        Assert.NotNull(clone);
        Assert.IsType<PdfDocument>(clone);
        Assert.NotSame(clone, original);
        Assert.Equal(original.Name, clone.Name);
        Assert.Equal(original.Author, clone.Author);
        Assert.Equal(original.IsSearchable, clone.IsSearchable);
        Assert.Equal(original.Version, clone.Version);
    }

    [Fact]
    public void RtfDocument_Clone_CreatesNewInstanceWithCorrectType()
    {
        var original = new RtfDocument
        {
            Name = "test.rtf",
            Size = 300,
            CreatedDate = new DateTime(2025, 1, 1),
            Author = "Test Author",
            Pages = 3,
            SupportsOLE = false,
            Encoding = "ASCII"
        };

        var clone = original.Clone();

        Assert.NotNull(clone);
        Assert.IsType<RtfDocument>(clone);
        Assert.NotSame(clone, original);
        Assert.Equal(original.Name, clone.Name);
        Assert.Equal(original.SupportsOLE, clone.SupportsOLE);
        Assert.Equal(original.Encoding, clone.Encoding);
    }

    [Fact]
    public void PdfDocument_Clone_ImplementsInterfacesCorrectly()
    {
        var original = new PdfDocument
        {
            Name = "interface_test.pdf"
        };

        var myCloneable = (IMyCloneable<PdfDocument>)original;
        var myClone = myCloneable.Clone();

        Assert.NotNull(myClone);
        Assert.IsType<PdfDocument>(myClone);

        var cloneable = (ICloneable)original;
        var standartClone = cloneable.Clone();

        Assert.NotNull(standartClone);
        Assert.IsType<PdfDocument>(standartClone);
    }

    [Fact]
    public void RtfDocument_Clone_ImplementsInterfacesCorrectly()
    {
        var original = new RtfDocument
        {
            Name = "interface_test.rtf"
        };

        var myCloneable = (IMyCloneable<RtfDocument>)original;
        var myClone = myCloneable.Clone();

        Assert.NotNull(myClone);
        Assert.IsType<RtfDocument>(myClone);

        var cloneable = (ICloneable)original;
        var standartClone = cloneable.Clone();

        Assert.NotNull(standartClone);
        Assert.IsType<RtfDocument>(standartClone);
    }

    [Fact]
    public void Document_Clone_PreservesPolymorphism()
    {
        Document[] documents =
        {
            new PdfDocument{ Name = "doc1.pdf", Author = "Author1" },
            new RtfDocument{ Name = "doc2.rtf", Author = "Author2" }
        };

        foreach(var doc in documents)
        {
            var clone = doc.Clone();

            Assert.NotNull(clone);
            Assert.IsAssignableFrom<Document>(clone);
            Assert.Equal(doc.Name, clone.Name);
            Assert.Equal(doc.Author, clone.Author);
        }
    }

    [Fact]
    public void File_ICloneable_ReturnsCorrectType()
    {
        ICloneable original = new File { Name = "test.txt" };

        var clone = original.Clone();

        Assert.NotNull(clone);
        Assert.IsType<File>(clone);
    }

    [Theory]
    [InlineData("test1.pdf", 100)]
    [InlineData("test2.pdf", 200)]
    [InlineData("test3.pdf", 300)]
    public void PdfDocument_Clone_WorksWithDifferentData(string name, long size)
    {
        var original = new PdfDocument { Name = name, Size = size };

        var clone = original.Clone();

        Assert.Equal(name, clone.Name);
        Assert.Equal(size, clone.Size);
    }
}
