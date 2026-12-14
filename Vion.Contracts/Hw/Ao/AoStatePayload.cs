namespace Vion.Contracts.Hw.Ao
{
    /// <summary>
    ///     Reports the current value of an analog output, published by the hardware-abstraction layer on
    ///     <see cref="Vion.Contracts.Mqtt.Topics.AoState" /> with content type
    ///     <see cref="Vion.Contracts.Mqtt.MessageMimeTypes.Json" />. Symmetric with <see cref="SetAoPayload" />.
    ///     <para>
    ///         The endpoint identity is carried by the topic
    ///         (<c>{installationTopic}/{spId}/{service}/{contract}/hw/ao/state</c>) and is deliberately absent from the
    ///         payload, so the topic is the single authority for it and the two can never disagree. A captured message
    ///         is therefore only interpretable together with its topic.
    ///     </para>
    ///     <para>
    ///         The value is the one applied, on the analog scale <see cref="Ai.AiStatePayload" /> defines: 0 is the lower
    ///         end of the signal's nominal range and 1 its upper end, and a range through zero is -1 to 1.
    ///     </para>
    /// </summary>
    /// <param name="Value">The applied value, 0 to 1 of the signal's range, or -1 to 1 for a range through zero.</param>
    public record AoStatePayload(double Value);
}
