namespace Vion.Contracts.TypeRef
{
    /// <summary>
    ///     What a path leads to in a type, as <see cref="TypePath.ResolvePath" /> returns it.
    /// </summary>
    /// <param name="Type">
    ///     The leaf's type: a <see cref="PrimitiveTypeRef" /> or an <see cref="EnumTypeRef" />, never wrapped in a
    ///     <see cref="NullableTypeRef" /> — nullability is <paramref name="IsNullable" />.
    /// </param>
    /// <param name="IsNullable">
    ///     <c>true</c> when a level on the path is nullable, or a field on it is not in its struct's
    ///     <see cref="StructTypeRef.Required" />. A position into an array does not make the leaf nullable.
    /// </param>
    public sealed record TypePathLeaf(TypeRef Type, bool IsNullable);
}
