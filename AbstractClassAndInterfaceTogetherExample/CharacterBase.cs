namespace AbstractClassAndInterfaceTogetherExample;

public interface IMovable
{
    public void Move();
}

public interface IDamagable
{
    public void Damage();
}

public abstract class Character: IMovable, IDamagable
{
    public abstract void Move();
    public abstract void Damage();
}

public class PlayerCharacter : Character
{
    private IMovable MoveProperty { get; init; }
    private IDamagable DamageProperty { get; init; }

    public PlayerCharacter(IMovable moveProperty, IDamagable damageProperty)
    {
        this.MoveProperty = moveProperty;
        this.DamageProperty = damageProperty;
    }
    
    public override void Move()
    {
        MoveProperty.Move();
    }

    public override void Damage()
    {
        DamageProperty.Damage();
    }
}

public class EnemyCharacter : Character
{
    private IMovable MoveProperty { get; init; }
    private IDamagable DamageProperty { get; init; }

    public EnemyCharacter(IMovable moveProperty, IDamagable damageProperty)
    {
        this.MoveProperty = moveProperty;
        this.DamageProperty = damageProperty;
    }
    public override void Move()
    {
        MoveProperty.Move();
    }

    public override void Damage()
    {
        DamageProperty.Damage();
    }
}


//Since we use aggregation (type of composition relationship) our code is more maintable
//Rather than we make the same changes seperately for the move or damage methods in both PlayerCharacter
//and EnemyCharacter we create a single control point for these methods
//This increase the maintablity
public class PhysicalMove: IMovable
{
    public void Move()
    {
        Console.WriteLine("Character is moving");
    } 
}

public class PhysicalDamage: IDamagable
{
    public void Damage()
    {
        Console.WriteLine("Character got damaged");
    }
}