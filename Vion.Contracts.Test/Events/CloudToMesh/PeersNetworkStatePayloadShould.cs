using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Vion.Contracts.Events;
using Vion.Contracts.Events.CloudToMesh;

namespace Vion.Contracts.Test.Events.CloudToMesh
{
    [TestClass]
    public class PeersNetworkStatePayloadShould
    {
        // Mirrors the platform wire convention: camelCase property names.
        private static readonly JsonSerializerOptions WireOptions = new()
                                                                    {
                                                                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                    };

        [TestMethod]
        public void CarryTheWireSchemaNameThatDrivesDispatch()
        {
            var schema = typeof(PeersNetworkStatePayload).GetCustomAttribute<SchemaAttribute>();

            Assert.IsNotNull(schema, "state body must carry a [Schema] attribute");
            Assert.AreEqual("PeersNetworkStatePayload", schema.Schema);
        }

        [TestMethod]
        public void RoundTripEveryPeer()
        {
            var payload = new PeersNetworkStatePayload(new List<PeerNetworkState>
                                                       {
                                                           new(Guid.NewGuid(),
                                                               "tenant/installation-b",
                                                               new List<string> { "gw-b.local", "10.0.0.2" },
                                                               8883),
                                                           new(Guid.NewGuid(), "tenant/installation-c", new List<string>(), 8884),
                                                       });

            var roundtripped = JsonSerializer.Deserialize<PeersNetworkStatePayload>(JsonSerializer.Serialize(payload, WireOptions), WireOptions)!;

            Assert.HasCount(payload.Peers.Count, roundtripped.Peers);
            for (var i = 0; i < payload.Peers.Count; i++)
            {
                Assert.AreEqual(payload.Peers[i].GatewayId, roundtripped.Peers[i].GatewayId);
                Assert.AreEqual(payload.Peers[i].InstallationTopic, roundtripped.Peers[i].InstallationTopic);
                CollectionAssert.AreEqual(payload.Peers[i].Addresses, roundtripped.Peers[i].Addresses);
                Assert.AreEqual(payload.Peers[i].BrokerMtlsPort, roundtripped.Peers[i].BrokerMtlsPort);
            }
        }

        [TestMethod]
        public void WriteThePortAsBrokerMtlsPort()
        {
            var payload = new PeersNetworkStatePayload([new PeerNetworkState(new Guid("0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873"), "tenant/installation-b", ["gw-2.local"], 8883)]);

            var json = JsonSerializer.Serialize(payload, EventsJsonContext.Default.PeersNetworkStatePayload);

            Assert.AreEqual("{\"peers\":[{\"gatewayId\":\"0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873\",\"installationTopic\":\"tenant/installation-b\",\"addresses\":[\"gw-2.local\"],\"brokerMtlsPort\":8883}]}",
                            json);
        }

        // Peers on older versions still carry "port". mesh and cloud-api read such a message without an error and see no
        // broker mTLS port, so this reads through the context they use, not through reflection options.
        [TestMethod]
        public void ReadAPeerCarryingTheOldPortWithBrokerMtlsPortZero()
        {
            const string json =
                "{\"peers\":[{\"gatewayId\":\"0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873\",\"installationTopic\":\"tenant/installation-b\",\"addresses\":[\"gw-2.local\"],\"port\":8883}]}";

            var payload = JsonSerializer.Deserialize(json, EventsJsonContext.Default.PeersNetworkStatePayload)!;

            Assert.HasCount(1, payload.Peers);
            Assert.AreEqual(new Guid("0e7a3f19-62c4-4d8b-9b15-a4f0c6d2e873"), payload.Peers[0].GatewayId);
            CollectionAssert.AreEqual(new List<string> { "gw-2.local" }, payload.Peers[0].Addresses);
            Assert.AreEqual(0, payload.Peers[0].BrokerMtlsPort);
        }
    }
}
