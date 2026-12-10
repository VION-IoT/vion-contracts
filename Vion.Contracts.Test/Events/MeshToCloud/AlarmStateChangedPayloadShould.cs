using System.Reflection;
using Vion.Contracts.Events.MeshToCloud;

namespace Vion.Contracts.Test.Events.MeshToCloud
{
    [TestClass]
    public class AlarmStateChangedPayloadShould
    {
        // A condition parameter's value can be null, and mesh sends it as "value": null. A round trip cannot pin this:
        // EventsJsonContext leaves RespectNullableAnnotations at its default, so it would pass with a non-null annotation
        // too. The declared nullability is what tells a sender it may pass null and a reader that it may get one.
        [TestMethod]
        public void DeclareAnAlarmParameterValueNullable()
        {
            var context = new NullabilityInfoContext();
            var type = typeof(AlarmStateChangedPayload.AlarmParameter);

            var property = context.Create(type.GetProperty(nameof(AlarmStateChangedPayload.AlarmParameter.Value))!);
            var parameter = context.Create(type.GetConstructor([typeof(string), typeof(object)])!.GetParameters()[1]);

            Assert.AreEqual(NullabilityState.Nullable, property.ReadState);
            Assert.AreEqual(NullabilityState.Nullable, parameter.WriteState);
        }
    }
}
