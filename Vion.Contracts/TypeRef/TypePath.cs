using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace Vion.Contracts.TypeRef
{
    /// <summary>
    ///     Resolves a path in a schema to the leaf it names. The rules of a path live here only, so every caller reads a
    ///     path the same way.
    /// </summary>
    public static class TypePath
    {
        /// <summary>
        ///     Resolves <paramref name="path" /> in <paramref name="schema" /> to the leaf it names: its type, whether the
        ///     schema lets it be null, and the steps the path takes, each with what the schema allows at it.
        ///     <para>
        ///         Each entry is one step down, read by what the schema has at that level: at a struct, a field name exactly
        ///         as in its <c>properties</c>, case-sensitive; at an array, a zero-based position in ASCII digits, no sign,
        ///         no leading zero except <c>"0"</c>, at most <see cref="int.MaxValue" />. Every position leads to the
        ///         array's item type. A nullable level is looked through. The path must end on a primitive or an enum.
        ///     </para>
        /// </summary>
        /// <param name="schema">
        ///     A JSON Schema 2020-12 document that <see cref="TypeSchemaSerialization.FromJsonSchema" /> accepts.
        /// </param>
        /// <param name="path">The entries to walk; <c>null</c> or empty means the schema's root.</param>
        /// <returns>
        ///     The leaf's type, unwrapped; whether it is nullable; whether the root is nullable; and one step per entry, in
        ///     order.
        /// </returns>
        /// <exception cref="InvalidSchemaException"><see cref="TypeSchemaSerialization.FromJsonSchema" /> refuses the schema.</exception>
        /// <exception cref="InvalidTypePathException">The path does not lead to a primitive or an enum.</exception>
        public static TypePathLeaf Resolve(JsonNode schema, IReadOnlyList<string>? path)
        {
            if (schema is null)
            {
                throw new ArgumentNullException(nameof(schema));
            }

            return Walk(TypeSchemaSerialization.FromJsonSchema(schema).Type, path ?? Array.Empty<string>());
        }

        private static TypePathLeaf Walk(TypeRef type, IReadOnlyList<string> path)
        {
            var (current, isRootNullable) = Unwrap(type);
            var steps = ImmutableArray.CreateBuilder<TypePathStep>(path.Count);
            for (var index = 0; index < path.Count; index++)
            {
                var entry = path[index];
                if (entry is null)
                {
                    throw new InvalidTypePathException($"The entry at index {index} of path {Format(path)} is null.");
                }

                bool isNullable;
                switch (current)
                {
                    case StructTypeRef structType:
                        var field = structType.Fields.FirstOrDefault(candidate => string.Equals(candidate.Name, entry, StringComparison.Ordinal)) ??
                                    throw EntryException(path, index, $"is not a field of struct '{structType.Title}'; its fields are {FieldNames(structType)}");

                        (current, isNullable) = Unwrap(field.Type);
                        steps.Add(new TypePathFieldStep(entry, structType.Required.Contains(entry, StringComparer.Ordinal), isNullable));
                        break;

                    case ArrayTypeRef arrayType:
                        if (!TryParsePosition(entry, out var position))
                        {
                            throw EntryException(path,
                                                 index,
                                                 $"is not a position into an array: a position is a zero-based index in digits, without sign, spaces or leading zeros, at most {int.MaxValue}");
                        }

                        (current, isNullable) = Unwrap(arrayType.Items);
                        steps.Add(new TypePathPositionStep(position, isNullable));
                        break;

                    default:
                        throw EntryException(path, index, $"goes on past {Describe(current)}, which has nothing below it");
                }
            }

            return current switch
            {
                PrimitiveTypeRef or EnumTypeRef => new TypePathLeaf(current, isRootNullable, steps.ToImmutable()),
                _ => throw new
                         InvalidTypePathException($"{(path.Count == 0 ? "The empty path" : $"Path {Format(path)}")} ends on {Describe(current)}; a path must end on a primitive or an enum."),
            };
        }

        // A level is nullable when it is wrapped in a NullableTypeRef; the wrappers are looked through to the type below.
        private static (TypeRef Type, bool IsNullable) Unwrap(TypeRef type)
        {
            var isNullable = false;
            while (type is NullableTypeRef nullable)
            {
                type = nullable.Inner;
                isNullable = true;
            }

            return (type, isNullable);
        }

        // A position is ASCII digits only — char.IsDigit would let other Unicode digits through — has exactly one
        // spelling: "2", never "02" — and is at most int.MaxValue, the largest index an array or list can have.
        private static bool TryParsePosition(string entry, out int position)
        {
            position = 0;
            if (entry.Length == 0)
            {
                return false;
            }

            // A zero followed by more digits ("02", "00") is a leading zero; "0" alone and "10" are positions.
            if (entry.Length > 1 && entry.StartsWith('0'))
            {
                return false;
            }

            foreach (var character in entry)
            {
                if (character is < '0' or > '9')
                {
                    return false;
                }
            }

            return int.TryParse(entry, NumberStyles.None, CultureInfo.InvariantCulture, out position);
        }

        private static InvalidTypePathException EntryException(IReadOnlyList<string> path, int index, string fault)
        {
            return new InvalidTypePathException($"The entry '{path[index]}' at index {index} of path {Format(path)} {fault}.");
        }

        private static string FieldNames(StructTypeRef structType)
        {
            return string.Join(", ", structType.Fields.Select(field => $"'{field.Name}'"));
        }

        private static string Describe(TypeRef type)
        {
            return type switch
            {
                PrimitiveTypeRef primitive => $"the primitive {primitive.Kind}",
                EnumTypeRef enumType => $"the enum '{enumType.Title}'",
                StructTypeRef structType => $"the struct '{structType.Title}'",
                ArrayTypeRef => "an array",
                _ => type.GetType().Name,
            };
        }

        private static string Format(IReadOnlyList<string> path)
        {
            return $"[{string.Join(",", path.Select(entry => entry is null ? "null" : $"\"{entry}\""))}]";
        }
    }
}
