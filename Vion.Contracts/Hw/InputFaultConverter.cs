using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vion.Contracts.Hw
{
    /// <summary>
    ///     Writes an <see cref="InputFault" /> as its member name, and reads every name but <c>OutOfRange</c>, by exact
    ///     text, as <see cref="InputFault.Error" />.
    ///     <para>
    ///         The standard string enum converter throws on a name it does not know, which loses the whole message. With
    ///         this one a reason can be added later, and a reader that does not know it still learns that the value is
    ///         not good. A fault that is not a string is still a <see cref="JsonException" />.
    ///     </para>
    /// </summary>
    public class InputFaultConverter : JsonConverter<InputFault>
    {
        /// <inheritdoc />
        public override InputFault Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException();
            }

            return reader.ValueTextEquals(nameof(InputFault.OutOfRange)) ? InputFault.OutOfRange : InputFault.Error;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, InputFault value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
