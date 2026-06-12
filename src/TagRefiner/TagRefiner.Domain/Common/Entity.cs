namespace TagRefiner.Domain.Common;

public abstract class Entity<T>
{
    public T Id { get; protected set; } = default!;
}
