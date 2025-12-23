using Lb2.Collections;
using Lb2.Models;

namespace Lb2;

class Program
{
    static void Main()
    {
        var mutable = new MutableCollection<MutableClass>();
        mutable.Add(new MutableClass { Value = 10 });
        mutable.Add(new MutableClass { Value = 5 });
        mutable.Add(new MutableClass { Value = 20 });

        Console.WriteLine("Mutable collection:");
        foreach (var item in mutable.GetItems())
            Console.WriteLine(item);

        var immutable = new ReadOnlySet<ImmutableClass>(new[]
        {
            new ImmutableClass { Value = 1 },
            new ImmutableClass { Value = 2 }
        });

        Console.WriteLine("\nImmutable collection:");
        foreach (var item in immutable.GetItems())
            Console.WriteLine(item);
    }
}