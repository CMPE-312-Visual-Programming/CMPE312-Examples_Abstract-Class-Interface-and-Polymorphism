namespace Interface_Example;

class Program
{
    static void PrintAll(IPrintable file)
    {
        file.Log();
        file.Print();
    }

    static void SaveAll(ISaveable file)
    {
        file.Save();
    }
    
    static void Main(string[] args)
    {
        IPrintable[] printableFiles = new IPrintable[] { new PDFFile(), new ImageFile(), new TextFile(), new PDFFile() };
        foreach (IPrintable printable in printableFiles)
        {
            PrintAll(printable);
        }
        ISaveable[] saveableFiles = new ISaveable[] { new PDFFile(), new ImageFile(), new TextFile(), new PDFFile() };
        foreach (ISaveable saveable in saveableFiles)
        {
            SaveAll(saveable);
        }

    }
}