namespace AbstractClassExample;

public abstract class Animal
{
   public Animal()
   {
      Console.WriteLine("An animal is instantiated!");
   }

   public abstract void Sound();
}

public class Cat: Animal
{
   public Cat():base()
   {
      Console.WriteLine("Cat is instantiated!");
   }
   public override void Sound()
   {
      Console.WriteLine("Cat say meowth!");
   }
}

public class Dog: Animal
{
   public Dog():base()
   {
      Console.WriteLine("Dog is instantiated!");
   }
   public override void Sound()
   {
      Console.WriteLine("Dog say woof!");
   }
}