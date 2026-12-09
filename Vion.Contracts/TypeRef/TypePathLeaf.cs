using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace Vion.Contracts.TypeRef
{
    /// <summary>
    ///     What a path leads to in a schema, as <see cref="TypePath.Resolve" /> returns it: the leaf, whether the root is
    ///     nullable, and the steps the path takes. Equality is by value, <see cref="Steps" /> element by element.
    ///     <para>
    ///         Built from <paramref name="Type" /> and <paramref name="IsNullable" /> alone, a leaf has no steps and
    ///         <see cref="IsRootNullable" /> equals <paramref name="IsNullable" />: the leaf of the empty path.
    ///     </para>
    /// </summary>
    /// <param name="Type">
    ///     The leaf's type: a <see cref="PrimitiveTypeRef" /> or an <see cref="EnumTypeRef" />, never wrapped in a
    ///     <see cref="NullableTypeRef" /> — nullability is <paramref name="IsNullable" />.
    /// </param>
    /// <param name="IsNullable">
    ///     <c>true</c> when a level on the path is nullable, or a field on it is not in its struct's
    ///     <see cref="StructTypeRef.Required" />: <see cref="IsRootNullable" />, or a step's
    ///     <see cref="TypePathStep.IsNullable" />, or a <see cref="TypePathFieldStep" /> not
    ///     <see cref="TypePathFieldStep.IsRequired" />.
    /// </param>
    public sealed record TypePathLeaf(TypeRef Type, bool IsNullable)
    {
        /// <summary>
        ///     <c>true</c> when the schema's root type is nullable.
        /// </summary>
        public bool IsRootNullable { get; } = IsNullable;

        /// <summary>
        ///     The steps of the path, one per entry, in order; empty for the empty path.
        /// </summary>
        public ImmutableArray<TypePathStep> Steps { get; } = ImmutableArray<TypePathStep>.Empty;

        /// <summary>
        ///     A leaf reached through <paramref name="steps" />. <see cref="IsNullable" /> follows from
        ///     <paramref name="isRootNullable" /> and the steps.
        /// </summary>
        /// <param name="type">The leaf's type, as <see cref="Type" />.</param>
        /// <param name="isRootNullable">Whether the schema's root type is nullable, as <see cref="IsRootNullable" />.</param>
        /// <param name="steps">The steps of the path, as <see cref="Steps" />.</param>
        public TypePathLeaf(TypeRef type, bool isRootNullable, ImmutableArray<TypePathStep> steps) : this(type, isRootNullable || MayBeNullOrAbsent(steps))
        {
            IsRootNullable = isRootNullable;
            Steps = steps;
        }

        public bool Equals(TypePathLeaf? other)
        {
            return other is not null && Type == other.Type && IsNullable == other.IsNullable && IsRootNullable == other.IsRootNullable && Steps.SequenceEqual(other.Steps);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Type);
            hash.Add(IsNullable);
            hash.Add(IsRootNullable);
            foreach (var step in Steps)
            {
                hash.Add(step);
            }

            return hash.ToHashCode();
        }

        // The generated one prints Steps as the array's type name; this prints the steps, so a failed comparison shows them.
        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append($"Type = {Type}, IsNullable = {IsNullable}, IsRootNullable = {IsRootNullable}, Steps = [{string.Join(", ", Steps)}]");

            return true;
        }

        private static bool MayBeNullOrAbsent(ImmutableArray<TypePathStep> steps)
        {
            if (steps.IsDefault)
            {
                throw new ArgumentException("Steps must be initialized; default(ImmutableArray<TypePathStep>) is not a valid value.", nameof(steps));
            }

            return steps.Any(step => step.IsNullable || step is TypePathFieldStep { IsRequired: false });
        }
    }
}
