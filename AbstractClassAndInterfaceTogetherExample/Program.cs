namespace AbstractClassAndInterfaceTogetherExample;

class Program
{
    static void Main(string[] args)
    {
        PhysicalMove physicalMove = new PhysicalMove();
        PhysicalDamage physicalDamage = new PhysicalDamage();
        //In following statements we see polymorphism, aggregation and dependency injection all together
        //
        //Polymorhism exist because we instantiate PlayerCharacter objects and EnemyCharacter objects under
        //Character type
        //
        //Aggregation exist because we send physicalMove and physicalDamage objects to the related properties
        //Also this operation is called dependency injection
        Character[] characters = new Character[]
        {
            new PlayerCharacter(physicalMove, physicalDamage),  
            new EnemyCharacter(physicalMove, physicalDamage)
        };

        //With using seperated interfaces we can control functionalities seperately
        foreach (IMovable movingCharacter in characters)
        {
            movingCharacter.Move();
        }

        foreach (IDamagable damagedCharacter in characters)
        {
            damagedCharacter.Damage();
        }
        
      
        
    }
}