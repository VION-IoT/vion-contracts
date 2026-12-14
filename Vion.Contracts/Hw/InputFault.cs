using System.Text.Json.Serialization;

namespace Vion.Contracts.Hw
{
    /// <summary>
    ///     Why the value of an input is not good. It stands beside the value on <see cref="Ai.AiStatePayload" /> and
    ///     <see cref="Ti.TiStatePayload" />, and is absent while the value is good: the value alone never says that it
    ///     is not. The JSON representation is the member name, written and read by <see cref="InputFaultConverter" />.
    ///     <para>
    ///         The payloads name that converter on their <c>Fault</c> property too, so they read the same through any
    ///         options. A bare <see cref="InputFault" />, or one on a type of your own, read through options that carry a
    ///         <see cref="JsonStringEnumConverter" /> gets that converter instead, which throws on an unknown name.
    ///     </para>
    /// </summary>
    [JsonConverter(typeof(InputFaultConverter))]
    public enum InputFault
    {
        /// <summary>
        ///     The sensor or the terminal reports an error, or the terminal cannot be read. The value beside it is 0 and
        ///     is not a measurement. A provider reports this one also when the terminal says the signal is out of range
        ///     at the same time.
        /// </summary>
        Error,

        /// <summary>
        ///     The signal is past its range. The value beside it is what was measured, or the range's end where the
        ///     hardware clamps, so it shows which side; use it with care. A broken wire can look like this.
        /// </summary>
        OutOfRange,
    }
}
