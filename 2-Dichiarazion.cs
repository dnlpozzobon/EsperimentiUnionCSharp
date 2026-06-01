/**
 * public union Pet(Cat, Dog)
 * Dog dog = new Dog();
 * Pet pet = dog;              // Implicit conversion
 * 
 * _ = pet switch
 * {
 *     Cat cat => ...,         // Implicit matching
 *     Dog dog => ...,
 * }
 *
 * */

public interface IUnion
{
    object? Value { get; }
}
#region Caso semplice

public record Cat();
public record Dog();
public record struct Pet : IUnion
{
    #region Pet
    private readonly object? _value;
    private Pet(Cat value)
    {
        _value = value;
    }

    private Pet(Dog value)
    {
        _value = value;
    }
    public object? Value => _value;
    public static implicit operator Pet(Cat cat) => new Pet(cat);
    public static implicit operator Pet(Dog dog) => new Pet(dog);
    #endregion
}

#endregion
#region caso option
/**
 * public union Option(Some<T>, None)
 *
 * */

public record struct Some<T>(T Value);
public record struct None();
public record struct Option<T> : IUnion
{
    #region Option
    private readonly object? _value;
    private Option(Some<T> value)
    {
        _value = value;
    }

    private Option(None value)
    {
        _value = value;
    }
    public object? Value => _value;
    public static implicit operator Option<T>(Some<T> some) => new Option<T>(some);
    public static implicit operator Option<T>(None none) => new Option<T>(none);
    #endregion
}


#endregion