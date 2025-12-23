namespace Lb2.Models;

public class ImmutableClass
{
    public int Value { get; init; }

    public override string ToString() => Value.ToString();
}