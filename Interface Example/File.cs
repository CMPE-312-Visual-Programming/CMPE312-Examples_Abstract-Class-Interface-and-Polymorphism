namespace Interface_Example;

public class PDFFile:IPrintable, ISaveable
{
    public void Print()
    {
        Console.WriteLine("Print PDF file");
    }

    public void Save()
    {
        Console.WriteLine("PDF file is saved");
    }
}

public class TextFile: IPrintable, ISaveable
{
    public void Print()
    {
        Console.WriteLine("Print Text file");
    }
    public void Save()
    {
        Console.WriteLine("Text file is saved");
    }
}

public class ImageFile : IPrintable, ISaveable
{
    public void Print()
    {
        Console.WriteLine("Print Image file");
    }
    
    public void Save()
    {
        Console.WriteLine("Image file is saved");
    }
}