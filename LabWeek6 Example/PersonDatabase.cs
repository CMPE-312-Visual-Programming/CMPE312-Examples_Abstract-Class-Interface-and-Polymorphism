namespace LabWeek6_Example;

interface ISaveable
{
    void Save();
}

interface IControlable
{
    void Control();
}

public abstract class Person
{ 
    protected string FullName{ get; init; }
    protected int Age{ get; set; }

    protected Person(string fullName, int age)
    {
        FullName = fullName;
        Age = age;
    }
    
   internal abstract void Login();
}

public class Student: Person, ISaveable
{
    public Student(string fullName, int age) : base(fullName, age)
    {
        Console.WriteLine($"Student {fullName} and {age} years old is instantiated");
    }

    internal override void Login()
    {
        Console.WriteLine($"Student {FullName} is logged in");
    }

    public void Save()
    {
        Console.WriteLine($"Student {FullName} has been saved");
    }
}

public class Personel: Person, IControlable
{
    public Personel(string fullName, int age) : base(fullName, age)
    {
        Console.WriteLine($"Personel {fullName} and {age} years old is instantiated");
    }

    internal override void Login()
    {
        Console.WriteLine($"Personel {FullName} is logged in");
    }

    public void Control()
    {
        Console.WriteLine($"Personel {FullName} make the controls");
    }
}