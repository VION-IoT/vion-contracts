using System.Text.Json.Serialization;

namespace Vion.Contracts.Hw.Ti
{
    /// <summary>
    ///     Reports the current value of a temperature input, published by the hardware-abstraction layer on
    ///     <see cref="Vion.Contracts.Mqtt.Topics.TiState" /> with content type
    ///     <see cref="Vion.Contracts.Mqtt.MessageMimeTypes.Json" />.
    ///     <para>
    ///         The endpoint identity is carried by the topic
    ///         (<c>{installationTopic}/{spId}/{service}/{contract}/hw/ti/state</c>) and is deliberately absent from the
    ///         payload, so the topic is the single authority for it and the two can never disagree. A captured message
    ///         is therefore only interpretable together with its topic.
    ///     </para>
    ///     <para>
    ///         The value is degrees Celsius, as measured: not normalized and not clamped. It is always sent, also beside
    ///         a fault, and is finite. Beside <see cref="InputFault.Error" /> a provider sends 0, which is not a
    ///         measurement, so a reader looks at the fault before it uses the value. Beside
    ///         <see cref="InputFault.OutOfRange" /> a provider sends what it measured, or the range's end where the
    ///         hardware clamps. The payload checks neither.
    ///     </para>
    /// </summary>
    /// <param name="Value">The temperature in degrees Celsius.</param>
    /// <param name="Fault">Why the value is not good, or <c>null</c> while it is; a good state has no <c>fault</c> field.</param>
    public record TiStatePayload(
        double Value,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [property: JsonConverter(typeof(InputFaultConverter))]
        InputFault? Fault = null);
}
