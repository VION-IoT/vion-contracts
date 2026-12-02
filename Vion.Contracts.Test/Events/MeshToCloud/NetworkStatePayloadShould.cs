using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Vion.Contracts.Events;
using Vion.Contracts.Events.MeshToCloud;

namespace Vion.Contracts.Test.Events.MeshToCloud
{
    [TestClass]
    public class NetworkStatePayloadShould
    {
        // Mirrors the platform wire convention: camelCase property names.
        private static readonly JsonSerializerOptions WireOptions = new()
                                                                    {
                                                                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                    };

        [TestMethod]
        public void CarryTheWireSchemaNameThatDrivesDispatch()
        {
            var schema = typeof(NetworkStatePayload).GetCustomAttribute<SchemaAttribute>();

            Assert.IsNotNull(schema, "state body must carry a [Schema] attribute");
            Assert.AreEqual("NetworkStatePayload", schema.Schema);
        }

        [TestMethod]
        public void RoundTripTheAddressesInOrderAndTheBrokerMtlsPort()
        {
            var payload = new NetworkStatePayload(new List<string> { "gw-1.local", "192.168.1.10", "fe80::1" }, 8883);

            var roundtripped = JsonSerializer.Deserialize<NetworkStatePayload>(JsonSerializer.Serialize(payload, WireOptions), WireOptions)!;

            CollectionAssert.AreEqual(payload.Addresses, roundtripped.Addresses);
            Assert.AreEqual(8883, roundtripped.BrokerMtlsPort);
        }

        [TestMethod]
        public void RoundTripAnEmptyAddressList()
        {
            var payload = new NetworkStatePayload(new List<string>(), 8883);

            var roundtripped = JsonSerializer.Deserialize<NetworkStatePayload>(JsonSerializer.Serialize(payload, WireOptions), WireOptions)!;

            Assert.IsNotNull(roundtripped.Addresses);
            Assert.IsEmpty(roundtripped.Addresses);
        }

        [TestMethod]
        public void WriteThePortAsBrokerMtlsPort()
        {
            var json = JsonSerializer.Serialize(new NetworkStatePayload(new List<string> { "gw-1.local" }, 8883), EventsJsonContext.Default.NetworkStatePayload);

            Assert.AreEqual("{\"addresses\":[\"gw-1.local\"],\"brokerMtlsPort\":8883}", json);
        }

        // Gateways on older versions still send "port". mesh and cloud-api read such a message without an error and see no
        // broker mTLS port, so this reads through the context they use, not through reflection options.
        [TestMethod]
        public void ReadAMessageCarryingTheOldPortWithBrokerMtlsPortZero()
        {
            var payload = JsonSerializer.Deserialize("{\"addresses\":[\"gw-1.local\"],\"port\":8883}", EventsJsonContext.Default.NetworkStatePayload)!;

            CollectionAssert.AreEqual(new List<string> { "gw-1.local" }, payload.Addresses);
            Assert.AreEqual(0, payload.BrokerMtlsPort);
        }
    }
}
