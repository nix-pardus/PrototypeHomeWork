namespace Prototype;

public sealed class RtfDocument : Document, IMyCloneable<RtfDocument>, ICloneable
{
    public bool SupportsOLE { get; set; }
    public string Encoding { get; set; } = "ANSI";

    public RtfDocument() { }

    public RtfDocument(string name, long size, DateTime createdDate, string author, int pages, bool supportsOLE, string encoding)
        : base(name, size, createdDate, author, pages)
    {
        SupportsOLE = supportsOLE;
        Encoding = encoding;
    }

    // Конструктор копирования
    private RtfDocument(RtfDocument other) : base(other)
    {
        SupportsOLE = other.SupportsOLE;
        Encoding = other.Encoding;
    }

    public override string GetFileInfo()
    {
        return base.GetFileInfo() + $", Encoding: {Encoding}, OLE Support: {SupportsOLE}";
    }

    // Клонирование через конструктор копирования
    public override RtfDocument Clone()
    {
        return new RtfDocument(this);
    }

    // Явная реализация IMyCloneable<RtfDocument>
    RtfDocument IMyCloneable<RtfDocument>.Clone()
    {
        return Clone();
    }
}
