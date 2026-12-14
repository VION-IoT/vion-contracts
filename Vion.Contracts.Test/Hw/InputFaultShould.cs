using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Vion.Contracts.Hw;
using Vion.Contracts.Hw.Ai;
using Vion.Contracts.Hw.Ti;
using Vion.Contracts.Mqtt;

namespace Vion.Contracts.Test.Hw
{
    /// <summary>
    ///     Pins how the fault beside an input's value is written and read, through <see cref="HwJsonContext" /> and
    ///     through plain reflection. The exact strings are the only guard on this wire shape: there is no CI
    ///     schema-diff check for <c>hw/*</c>.
    /// </summary>
    [TestClass]
    public class InputFaultShould
    {
        private static readonly JsonSerializerOptions WireOptions = new()
                                                                    {
                                                                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
                                                                    };

        [TestMethod]
        public void WriteNoFaultFieldForAGoodValue()
        {
            AssertWritten(new AiStatePayload(0.5), HwJsonContext.Default.AiStatePayload, "{\"value\":0.5}");
            AssertWritten(new TiStatePayload(21.4), HwJsonContext.Default.TiStatePayload, "{\"value\":21.4}");
        }

        [TestMethod]
        public void WriteAFaultByItsNameBesideTheValue()
        {
            AssertWritten(new AiStatePayload(0, InputFault.OutOfRange), HwJsonContext.Default.AiStatePayload, "{\"value\":0,\"fault\":\"OutOfRange\"}");
            AssertWritten(new TiStatePayload(0, InputFault.Error), HwJsonContext.Default.TiStatePayload, "{\"value\":0,\"fault\":\"Error\"}");
        }

        [TestMethod]
        [DataRow("{\"value\":0.5}")]
        [DataRow("{\"value\":0.5,\"fault\":null}")]
        public void ReadAnAbsentOrNullFaultAsNoFault(string json)
        {
            AssertRead(json, HwJsonContext.Default.AiStatePayload, new AiStatePayload(0.5));
            AssertRead(json, HwJsonContext.Default.TiStatePayload, new TiStatePayload(0.5));
        }

        [TestMethod]
        [DataRow("OutOfRange", InputFault.OutOfRange)]
        [DataRow("Error", InputFault.Error)]
        [DataRow("SensorGone", InputFault.Error)]
        [DataRow("", InputFault.Error)]
        [DataRow("outOfRange", InputFault.Error)]
        public void ReadEveryNameButOutOfRangeAsError(string name, InputFault expected)
        {
            var json = $"{{\"value\":0,\"fault\":\"{name}\"}}";

            AssertRead(json, HwJsonContext.Default.AiStatePayload, new AiStatePayload(0, expected));
            AssertRead(json, HwJsonContext.Default.TiStatePayload, new TiStatePayload(0, expected));
        }

        [TestMethod]
        public void ReadAnUnknownNameAsErrorThroughOptionsThatCarryTheStandardEnumConverter()
        {
            // A converter in the options outranks the one on the enum type, and the standard one throws on a name it
            // does not know. dale's options carry it.
            var options = new JsonSerializerOptions(WireOptions) { Converters = { new JsonStringEnumConverter() } };
            const string json = "{\"value\":0,\"fault\":\"SensorGone\"}";

            Assert.AreEqual(new AiStatePayload(0, InputFault.Error), JsonSerializer.Deserialize<AiStatePayload>(json, options));
            Assert.AreEqual(new TiStatePayload(0, InputFault.Error), JsonSerializer.Deserialize<TiStatePayload>(json, options));
        }

        [TestMethod]
        [DataRow("7")]
        [DataRow("true")]
        [DataRow("{}")]
        [DataRow("[]")]
        public void RefuseAFaultThatIsNotText(string fault)
        {
            var json = $"{{\"value\":0,\"fault\":{fault}}}";

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, HwJsonContext.Default.AiStatePayload));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, HwJsonContext.Default.TiStatePayload));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<AiStatePayload>(json, WireOptions));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<TiStatePayload>(json, WireOptions));
        }

        [TestMethod]
        public void LeaveAReaderWithoutTheFieldTheValueAlone()
        {
            var read = JsonSerializer.Deserialize<ValueOnly>("{\"value\":0,\"fault\":\"Error\"}", WireOptions);

            Assert.AreEqual(new ValueOnly(0), read);
        }

        [TestMethod]
        [DataRow(Topics.Ti, "/hw/ti")]
        [DataRow(Topics.TiState, "/hw/ti/state")]
        public void PublishTheTemperatureStateOnItsOwnTopic(string topic, string expected)
        {
            Assert.AreEqual(expected, topic);
        }

        private static void AssertWritten<T>(T value, JsonTypeInfo<T> typeInfo, string expectedJson)
        {
            Assert.AreEqual(expectedJson, JsonSerializer.Serialize(value, typeInfo), $"{typeof(T).Name} through HwJsonContext");
            Assert.AreEqual(expectedJson, JsonSerializer.Serialize(value, WireOptions), $"{typeof(T).Name} through reflection");
        }

        private static void AssertRead<T>(string json, JsonTypeInfo<T> typeInfo, T expected)
        {
            Assert.AreEqual(expected, JsonSerializer.Deserialize(json, typeInfo), $"{typeof(T).Name} through HwJsonContext");
            Assert.AreEqual(expected, JsonSerializer.Deserialize<T>(json, WireOptions), $"{typeof(T).Name} through reflection");
        }

        // AiStatePayload as it was before the fault: what a runtime on an earlier package deserialises into.
        private sealed record ValueOnly(double Value);
    }
}
