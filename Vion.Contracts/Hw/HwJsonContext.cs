using System.Text.Json.Serialization;
using Vion.Contracts.Hw.Ai;
using Vion.Contracts.Hw.Ao;
using Vion.Contracts.Hw.Di;
using Vion.Contracts.Hw.Do;
using Vion.Contracts.Hw.Modbus;
using Vion.Contracts.Hw.Ti;

// ReSharper disable PartialTypeWithSinglePart this must be a partial class because it is generated

namespace Vion.Contracts.Hw
{
    /// <summary>
    ///     Source-generation context for every <c>hw/*</c> payload, shipped here so that the hardware-abstraction
    ///     layers and dale share one AOT-safe entry point instead of each declaring their own — a second context would
    ///     be a second place for the wire options to drift.
    ///     <para>
    ///         Both NativeAOT hardware-abstraction layers publish with reflection trimmed away, so the reflection-based
    ///         <c>JsonSerializer.Serialize(object, Type)</c> overloads are not available to them. Going through
    ///         <see cref="Default" /> — <c>JsonSerializer.Serialize(payload, HwJsonContext.Default.DiStatePayload)</c> —
    ///         keeps them free of <c>IL2026</c> / <c>IL3050</c>.
    ///     </para>
    ///     <para>
    ///         The options here mirror the platform wire convention (camelCase property names and dictionary keys), the
    ///         same pair dale configures in <c>Vion.Dale.Sdk.Mqtt.JsonSerialization.DefaultOptions</c>. Enums are
    ///         deliberately <b>not</b> listed under <c>Converters</c>: <see cref="ModbusFunctionCode" /> and
    ///         <see cref="ModbusResponseCode" /> pin their name-not-number representation with a
    ///         <see cref="JsonConverterAttribute" /> on the type itself, which this context honours. Repeating them
    ///         here would be a second source of truth for the same decision, and only one of the two would be read.
    ///         <see cref="InputFault" /> does the same with <see cref="InputFaultConverter" />.
    ///     </para>
    /// </summary>
    [JsonSerializable(typeof(DiStatePayload))]
    [JsonSerializable(typeof(DoStatePayload))]
    [JsonSerializable(typeof(SetDoPayload))]
    [JsonSerializable(typeof(AiStatePayload))]
    [JsonSerializable(typeof(AoStatePayload))]
    [JsonSerializable(typeof(SetAoPayload))]
    [JsonSerializable(typeof(TiStatePayload))]
    [JsonSerializable(typeof(GetModbusPayload))]
    [JsonSerializable(typeof(GetModbusResponsePayload))]
    [JsonSerializable(typeof(SetModbusPayload))]
    [JsonSerializable(typeof(SetModbusResponsePayload))]

    // The enums are serializable in their own right so a caller can round-trip a bare function code, response code or
    // fault through the context, not only as a field of a payload.
    [JsonSerializable(typeof(ModbusFunctionCode))]
    [JsonSerializable(typeof(ModbusResponseCode))]
    [JsonSerializable(typeof(InputFault))]
    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DictionaryKeyPolicy = JsonKnownNamingPolicy.CamelCase)]
    public partial class HwJsonContext : JsonSerializerContext;
}
