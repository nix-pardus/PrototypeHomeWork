namespace Prototype;

public abstract class Document : File, IMyCloneable<Document>, ICloneable
{
    public string Author { get; set; }
    public int Pages { get; set; }

    protected Document() { }

    protected Document(string name, long size, DateTime createdDate, string author, int pages)
        : base(name, size, createdDate)
    {
        Author = author;
        Pages = pages;
    }

    // Конструктор копирования
    protected Document(Document other) : base(other)
    {
        Author = other.Author;
        Pages = other.Pages;
    }

    public override string GetFileInfo()
    {
        return base.GetFileInfo() + $", Author: {Author}, Pages: {Pages}";
    }

    // Абстрактные методы для клонирования - должны быть реализованы в производных классах
    public abstract new Document Clone();

    // Явная реализация ICloneable
    object ICloneable.Clone()
    {
        return Clone();
    }

    // Явная реализация IMyCloneable<Document>
    Document IMyCloneable<Document>.Clone()
    {
        return Clone();
    }
}
