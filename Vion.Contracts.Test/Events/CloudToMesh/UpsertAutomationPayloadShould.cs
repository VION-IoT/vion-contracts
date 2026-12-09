using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vion.Contracts.Events;
using Vion.Contracts.Events.CloudToMesh.Automations;

namespace Vion.Contracts.Test.Events.CloudToMesh
{
    [TestClass]
    public class UpsertAutomationPayloadShould
    {
        private const string ParameterWithoutPath = "{\"name\":\"t\",\"identifier\":\"a.b.c.temperature\",\"type\":\"Property\",\"schema\":{\"type\":\"number\"}}";

        [TestMethod]
        public void ReadAParameterWithoutAPathAsBefore()
        {
            var payload = JsonSerializer.Deserialize(Payload(ParameterWithoutPath), EventsJsonContext.Default.UpsertAutomationPayload)!;

            var parameter = payload.Automation.ConditionConfig!.Parameters.Single();
            Assert.IsNull(parameter.Path);
            Assert.AreEqual("a.b.c.temperature", parameter.Identifier);
            Assert.AreEqual(ParameterType.Property, parameter.Type);
        }

        [TestMethod]
        public void RoundTripAParameterPath()
        {
            const string parameterWithPath =
                "{\"name\":\"current\",\"identifier\":\"a.b.c.meter\",\"type\":\"Property\",\"schema\":{\"type\":\"number\"},\"path\":[\"phases\",\"2\",\"current\"]}";

            var payload = JsonSerializer.Deserialize(Payload(parameterWithPath), EventsJsonContext.Default.UpsertAutomationPayload)!;

            CollectionAssert.AreEqual(new[] { "phases", "2", "current" }, payload.Automation.ConditionConfig!.Parameters.Single().Path);
            var written = JsonNode.Parse(JsonSerializer.Serialize(payload, EventsJsonContext.Default.UpsertAutomationPayload))!;
            Assert.AreEqual("[\"phases\",\"2\",\"current\"]", written["automation"]!["conditionConfig"]!["parameters"]![0]!["path"]!.ToJsonString());
        }

        private static string Payload(string parameter)
        {
            return
                "{\"automation\":{\"onActivate\":{\"actions\":[]},\"id\":\"6f9619ff-8b86-d011-b42d-00c04fc964ff\",\"name\":\"n\",\"automationType\":\"Rule\",\"triggerType\":\"Condition\"," +
                $"\"conditionConfig\":{{\"expression\":\"t > 1\",\"parameters\":[{parameter}]}}}}}}";
        }
    }
}
