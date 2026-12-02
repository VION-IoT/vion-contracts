using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Vion.Contracts.Events;
using Vion.Contracts.Events.MeshToCloud;

namespace Vion.Contracts.Test.Events.MeshToCloud
{
    [TestClass]
    public class BridgingStatePayloadShould
    {
        // Mirrors the platform wire convention: camelCase property names, and BridgeConnectionStatus as its member name.
        private static readonly JsonSerializerOptions WireOptions = new()
                                                                    {
                                                                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                        Converters = { new JsonStringEnumConverter<BridgeConnectionStatus>() },
                                                                    };

        [TestMethod]
        public void CarryTheWireSchemaNameThatDrivesDispatch()
        {
            var schema = typeof(BridgingStatePayload).GetCustomAttribute<SchemaAttribute>();

            Assert.IsNotNull(schema, "state body must carry a [Schema] attribute");
            Assert.AreEqual("BridgingStatePayload", schema.Schema);
        }

        [TestMethod]
        public void RoundTripEveryStatusAsItsName()
        {
            var payload = new BridgingStatePayload(new List<BridgeState>
                                                   {
                                                       new(new Guid("5b1d0c9e-3a47-4f2b-8e6d-0c2a9f4b7d11"), BridgeConnectionStatus.Unknown),
                                                       new(new Guid("c84f2a60-9d1e-4b37-a5f2-6e3b8d0c1a92"), BridgeConnectionStatus.Disconnected),
                                                       new(new Guid("0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873"), BridgeConnectionStatus.Connected),
                                                   });

            var json = JsonSerializer.Serialize(payload, WireOptions);
            var roundtripped = JsonSerializer.Deserialize<BridgingStatePayload>(json, WireOptions)!;

            StringAssert.Contains(json, "\"status\":\"Unknown\"");
            StringAssert.Contains(json, "\"status\":\"Disconnected\"");
            StringAssert.Contains(json, "\"status\":\"Connected\"");
            CollectionAssert.AreEqual(payload.Bridges, roundtripped.Bridges);
        }

        [TestMethod]
        public void RoundTripAnEmptyBridgeList()
        {
            var payload = new BridgingStatePayload(new List<BridgeState>());

            var roundtripped = JsonSerializer.Deserialize<BridgingStatePayload>(JsonSerializer.Serialize(payload, WireOptions), WireOptions)!;

            Assert.IsNotNull(roundtripped.Bridges);
            Assert.IsEmpty(roundtripped.Bridges);
        }

        [TestMethod]
        public void ReadABridgeWithoutAStatusAsUnknown()
        {
            const string json = "{\"bridges\":[{\"gatewayId\":\"0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873\"}]}";

            var payload = JsonSerializer.Deserialize<BridgingStatePayload>(json, WireOptions)!;

            Assert.HasCount(1, payload.Bridges);
            Assert.AreEqual(new Guid("0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873"), payload.Bridges[0].GatewayId);
            Assert.AreEqual(BridgeConnectionStatus.Unknown, payload.Bridges[0].Status);
        }
    }
}
