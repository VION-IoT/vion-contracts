using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Vion.Contracts.Events.CloudToMesh.Automations
{
    public class Automation
    {
        public required Activation OnActivate { get; set; }

        public List<Schedule>? Schedules { get; set; }

        public Guid Id { get; set; }

        public required string Name { get; set; }

        public AutomationType AutomationType { get; set; }

        public TriggerType TriggerType { get; set; }

        public Activation? OnDeactivate { get; set; }

        public Condition? ConditionConfig { get; init; }

        public Hysteresis? HysteresisConfig { get; set; }

        public class Condition
        {
            public required string Expression { get; init; }

            public required List<Parameter> Parameters { get; init; }

            public class Parameter
            {
                public required string Name { get; set; }

                public required string Identifier { get; set; }

                public ParameterType Type { get; set; }

                /// <summary>
                ///     JSON Schema 2020-12 (Dale profile) describing the whole value of the property or measuring point
                ///     <see cref="Identifier" /> names.
                ///     Required for <see cref="ParameterType.Property" /> and <see cref="ParameterType.MeasuringPoint" /> parameters.
                /// </summary>
                public JsonNode? Schema { get; set; }

                /// <summary>
                ///     The part of the value this parameter reads. <see cref="Identifier" /> names a property or measuring
                ///     point; the path goes down into its value, one entry per step: a field name at a struct, a zero-based
                ///     position at an array. Null or empty means the whole value.
                ///     <see cref="Vion.Contracts.TypeRef.TypePath.ResolvePath" /> tells what a path leads to in
                ///     <see cref="Schema" />.
                /// </summary>
                public List<string>? Path { get; set; }
            }
        }

        public class Schedule
        {
            public ScheduleType Type { get; set; }

            public required string Value { get; set; }

            public string? TimeZone { get; set; }
        }

        public class Activation
        {
            public required List<Action> Actions { get; set; }

            public Timing? TimingConfig { get; set; }

            public class Timing
            {
                public TimingType Type { get; set; }

                public TimingUnit Unit { get; set; }

                public int Value { get; set; }
            }

            public class Action
            {
                public ActionType Type { get; set; }

                public required string Identifier { get; set; }

                public JsonNode? Value { get; set; }

                /// <summary>
                ///     JSON Schema 2020-12 (Dale profile) describing the value type of the target property.
                ///     Required for <see cref="ActionType.SetProperty" /> actions.
                /// </summary>
                public JsonNode? Schema { get; set; }
            }
        }

        public class Hysteresis
        {
            public required string Raise { get; set; }

            public required string Clear { get; set; }
        }
    }

    public enum AutomationType
    {
        Rule,

        Alarm,

        Schedule,
    }

    public enum TriggerType
    {
        Condition,

        Schedule,
    }

    public enum ScheduleType
    {
        OneTime,

        Recurring,
    }

    public enum ActionType
    {
        SetProperty,

        RaiseAlarm,

        ResolveAlarm,
    }

    public enum TimingType
    {
        Sustain,
    }

    public enum TimingUnit
    {
        Seconds,

        Minutes,

        Hours,
    }

    public enum ParameterType
    {
        Property = 0,

        MeasuringPoint = 1,
    }
}
