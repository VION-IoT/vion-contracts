namespace Vion.Contracts.TypeRef
{
    /// <summary>
    ///     One step of a path through a schema, as <see cref="TypePathLeaf.Steps" /> lists them: into a field of a struct,
    ///     a <see cref="TypePathFieldStep" />, or to a position in an array, a <see cref="TypePathPositionStep" />.
    /// </summary>
    /// <param name="IsNullable"><c>true</c> when the type the step reaches is nullable.</param>
    public abstract record TypePathStep(bool IsNullable);

    /// <summary>
    ///     A step into a field of a struct.
    /// </summary>
    /// <param name="Name">The field's name, as in its struct's <c>properties</c>.</param>
    /// <param name="IsRequired">
    ///     <c>true</c> when the field is in its struct's <see cref="StructTypeRef.Required" />. Independent of
    ///     <paramref name="IsNullable" />: a field outside <c>required</c> whose type is not nullable may be absent, not null.
    /// </param>
    /// <param name="IsNullable"><c>true</c> when the field's type is nullable.</param>
    public sealed record TypePathFieldStep(string Name, bool IsRequired, bool IsNullable) : TypePathStep(IsNullable);

    /// <summary>
    ///     A step to a position in an array. Every position reaches the array's item type.
    /// </summary>
    /// <param name="Position">The zero-based position.</param>
    /// <param name="IsNullable"><c>true</c> when the array's item type is nullable.</param>
    public sealed record TypePathPositionStep(int Position, bool IsNullable) : TypePathStep(IsNullable);
}
