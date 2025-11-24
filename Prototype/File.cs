namespace Prototype;

public class File : IMyCloneable<File>, ICloneable
{
    public string Name { get; set; }
    public long Size { get; set; }
    public DateTime CreatedDate { get; set; }

    public File() { }

    public File(string name, long size, DateTime createdDate)
    {
        Name = name;
        Size = size;
        CreatedDate = createdDate;
    }

    // Конструктор копирования
    protected File(File other)
    {
        Name = other.Name;
        Size = other.Size;
        CreatedDate = other.CreatedDate;
    }

    public virtual string GetFileInfo()
    {
        return $"File: {Name}, Size: {Size} bytes, Created: {CreatedDate:yyyy-MM-dd}";
    }

    // Клонирование через конструктор
    public virtual File Clone()
    {
        return new File(this);
    }

    // Явная реализация ICloneable
    object ICloneable.Clone()
    {
        return Clone();
    }
}
