namespace AbstractClassExample;

class Program
{
    static void Main(string[] args)
    {
        Animal[] animals = new Animal[]{new Cat(), new Dog()};
        foreach (Animal animal in animals)
        {
            animal.Sound();
        }
    }
}