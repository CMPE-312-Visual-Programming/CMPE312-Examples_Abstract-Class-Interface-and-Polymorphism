namespace Interface_Example;

internal interface IPrintable
{
    public void Print();

    public void Log()
    {
        Console.WriteLine("Printing file");
    }
}

public interface ISaveable
{
    public void Save();
}