using Lb2.Collections;

namespace Lb2.Collections;

public class ReadOnlySet<T> : ImmutableCollection<T>
{
    public ReadOnlySet(IEnumerable<T> items) : base(items) { }
}