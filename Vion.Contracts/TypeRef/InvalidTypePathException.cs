using System;

namespace Vion.Contracts.TypeRef
{
    /// <summary>
    ///     Thrown by <see cref="TypePath.ResolvePath" /> when a path does not lead to a primitive or an enum in the type
    ///     it walks: an entry that is not a field of its struct, not a position into its array, or goes on past a
    ///     primitive or an enum; or a path that ends on a struct or an array. The message names the entry and its
    ///     index in the path where an entry is at fault, and what the path ends on where it ends on a struct or an
    ///     array. Distinct from <see cref="InvalidSchemaException" />, which is a schema the parser refuses.
    /// </summary>
    public sealed class InvalidTypePathException : Exception
    {
        public InvalidTypePathException(string message) : base(message)
        {
        }
    }
}
