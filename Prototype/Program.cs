using Prototype;
using File = Prototype.File;

Console.WriteLine("=== Демонстрация клонирования объектов ===\n");

var originalFile = new File
{
    Name = "data.txt",
    Size = 1024,
    CreatedDate = new DateTime(2024, 1, 15)
};

var originalPdf = new PdfDocument
{
    Name = "report.pdf",
    Size = 2048,
    CreatedDate = new DateTime(2024, 1, 20),
    Author = "John Doe",
    Pages = 25,
    IsSearchable = true,
    Version = "1.4"
};

var originalRtf = new RtfDocument
{
    Name = "contract.rtf",
    Size = 3072,
    CreatedDate = new DateTime(2024, 1, 25),
    Author = "Jane Smith",
    Pages = 10,
    SupportsOLE = true,
    Encoding = "UTF-8"
};

Console.WriteLine("1. ОРИГИНАЛЬНЫЕ ОБЪЕКТЫ:");
Console.WriteLine(originalFile.GetFileInfo());
Console.WriteLine(originalPdf.GetFileInfo());
Console.WriteLine(originalRtf.GetFileInfo());

var clonedFile = originalFile.Clone();
var clonedPdf = originalPdf.Clone();
var clonedRtf = originalRtf.Clone();

Console.WriteLine("\n2. КЛОНИРОВАННЫЕ ОБЪЕКТЫ:");
Console.WriteLine(clonedFile.GetFileInfo());
Console.WriteLine(clonedPdf.GetFileInfo());
Console.WriteLine(clonedRtf.GetFileInfo());

Console.WriteLine("\n3. ДЕМОНСТРАЦИЯ ИНТЕРФЕЙСОВ:");

IMyCloneable<PdfDocument> pdfCloneable = originalPdf;
var interfacePdfClone = pdfCloneable.Clone();
Console.WriteLine($"IMyCloneable клон: {interfacePdfClone.GetFileInfo()}");

ICloneable cloneablePdf = originalPdf;
var standardClone = (PdfDocument)cloneablePdf.Clone();
Console.WriteLine($"ICloneable клон: {standardClone.GetFileInfo()}");

Console.WriteLine("\n4. ТЕСТИРОВАНИЕ НЕЗАВИСИМОСТИ КЛОНОВ:");

originalPdf.Name = "MODIFIED_ORIGINAL.pdf";
originalPdf.Author = "MODIFIED AUTHOR";

Console.WriteLine("После модификации оригиналов:");
Console.WriteLine($"Оригинал PDF: {originalPdf.GetFileInfo()}");
Console.WriteLine($"Клон PDF: {clonedPdf.GetFileInfo()}");

Console.WriteLine("\n5. ПОЛИМОРФНОЕ ПОВЕДЕНИЕ:");

File[] files = { originalFile, originalPdf, originalRtf, clonedPdf };

foreach (var file in files)
{
    Console.WriteLine($"Тип: {file.GetType().Name}, Info: {file.GetFileInfo()}");

    if (file is ICloneable cloneable)
    {
        var polyClone = cloneable.Clone();
        Console.WriteLine($"  Полиморфный клон создан: {((File)polyClone).Name}");
    }
}

Console.WriteLine("\n=== Демонстрация завершена ===");
