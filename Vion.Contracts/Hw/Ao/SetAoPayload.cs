namespace Vion.Contracts.Hw.Ao
{
    /// <summary>
    ///     Commands an analog output to a value, published by dale on
    ///     <see cref="Vion.Contracts.Mqtt.Topics.AoSet" /> with content type
    ///     <see cref="Vion.Contracts.Mqtt.MessageMimeTypes.Json" />. The target endpoint is identified by the topic.
    ///     <para>
    ///         The value is on the analog scale <see cref="Ai.AiStatePayload" /> defines: 0 is the lower end of the
    ///         signal's nominal range and 1 its upper end, and a range through zero is -1 to 1. A provider refuses a value
    ///         outside the range rather than clamping it; the two ends are inside it.
    ///     </para>
    /// </summary>
    /// <param name="Value">The value to drive, 0 to 1 of the signal's range, or -1 to 1 for a range through zero.</param>
    public record SetAoPayload(double Value);
}
