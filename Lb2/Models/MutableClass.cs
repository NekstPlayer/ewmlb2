namespace Lb2.Models;

public class MutableClass
{
    public int Value { get; set; }

    public override string ToString() => Value.ToString();
}