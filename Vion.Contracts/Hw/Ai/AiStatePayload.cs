using System.Text.Json.Serialization;

namespace Vion.Contracts.Hw.Ai
{
    /// <summary>
    ///     Reports the current value of an analog input, published by the hardware-abstraction layer on
    ///     <see cref="Vion.Contracts.Mqtt.Topics.AiState" /> with content type
    ///     <see cref="Vion.Contracts.Mqtt.MessageMimeTypes.Json" />.
    ///     <para>
    ///         The endpoint identity is carried by the topic
    ///         (<c>{installationTopic}/{spId}/{service}/{contract}/hw/ai/state</c>) and is deliberately absent from the
    ///         payload, so the topic is the single authority for it and the two can never disagree. A captured message
    ///         is therefore only interpretable together with its topic.
    ///     </para>
    ///     <para>
    ///         <b>What an analog value means</b>, on inputs and outputs alike: 0 is the lower end of the signal's range
    ///         and 1 its upper end. The range is the nominal one of the terminal type, or of the mode it is in: 0 to 10 V,
    ///         0 to 20 mA or 4 to 20 mA. A range that runs through zero is -1 to 1 and 0 stays 0: on -10 to 10 V, 0 is
    ///         0 V, 1 is 10 V and -1 is -10 V. The scale is linear in the signal. What 0 and 1 stand for, such as
    ///         0 to 10 bar, is the business of the logic that reads the value, and so is a sensor whose span is not the
    ///         terminal's.
    ///     </para>
    ///     <para>
    ///         A provider passes a reading past the range on, such as 1.02, and never clamps it itself. The number never
    ///         stands for a fault: hardware that clamps may report exactly 0 for a signal below its range, and only
    ///         <c>fault</c> tells that from a real 0. A signal resting on an end of its range is not a fault: a provider
    ///         reports <see cref="InputFault.OutOfRange" /> only beyond what the terminal's tolerance explains.
    ///     </para>
    ///     <para>
    ///         The value is always sent, also beside a fault, and is finite. Beside <see cref="InputFault.Error" /> a
    ///         provider sends 0; beside <see cref="InputFault.OutOfRange" /> what it measured, or the range's end where
    ///         the hardware clamps. The payload checks neither.
    ///     </para>
    /// </summary>
    /// <param name="Value">The input value, 0 to 1 of the signal's range, or -1 to 1 for a range through zero.</param>
    /// <param name="Fault">Why the value is not good, or <c>null</c> while it is; a good state has no <c>fault</c> field.</param>
    public record AiStatePayload(
        double Value,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [property: JsonConverter(typeof(InputFaultConverter))]
        InputFault? Fault = null);
}
