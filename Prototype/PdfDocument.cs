namespace Prototype;

public sealed class PdfDocument : Document, IMyCloneable<PdfDocument>, ICloneable
{
    public bool IsSearchable { get; set; }
    public string Version { get; set; } = "1.0";

    public PdfDocument() { }

    public PdfDocument(string name, long size, DateTime createdDate, string author, int pages, bool isSearchable, string version)
        : base(name, size, createdDate, author, pages)
    {
        IsSearchable = isSearchable;
        Version = version;
    }

    // Конструктор копирования
    private PdfDocument(PdfDocument other) : base(other)
    {
        IsSearchable = other.IsSearchable;
        Version = other.Version;
    }

    public override string GetFileInfo()
    {
        return base.GetFileInfo() + $", PDF Version: {Version}, Searchable: {IsSearchable}";
    }

    // Клонирование через конструктор копирования
    public override PdfDocument Clone()
    {
        return new PdfDocument(this);
    }

    // Явная реализация IMyCloneable<PdfDocument>
    PdfDocument IMyCloneable<PdfDocument>.Clone()
    {
        return Clone();
    }
}
