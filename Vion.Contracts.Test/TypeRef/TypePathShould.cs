using System;
using System.Collections.Immutable;
using System.Text.Json.Nodes;
using Vion.Contracts.Events.CloudToMesh.Automations;
using Vion.Contracts.TypeRef;

namespace Vion.Contracts.Test.TypeRef
{
    [TestClass]
    public class TypePathShould
    {
        // Meter { frequency: number, phases: Phase[] }, Phase { voltage: number, current: number }; every field required,
        // nothing nullable. Parsed from JSON, as both callers hold it.
        private const string MeterJson = """
                                         {
                                           "type": "object", "title": "Meter", "additionalProperties": false,
                                           "properties": {
                                             "frequency": { "type": "number" },
                                             "phases": {
                                               "type": "array",
                                               "items": {
                                                 "type": "object", "title": "Phase", "additionalProperties": false,
                                                 "properties": { "voltage": { "type": "number" }, "current": { "type": "number" } },
                                                 "required": ["voltage", "current"]
                                               }
                                             }
                                           },
                                           "required": ["frequency", "phases"]
                                         }
                                         """;

        private static readonly PrimitiveTypeRef Number = new(PrimitiveKind.Double);

        private static readonly EnumTypeRef Mode = new("Mode", ["Eco", "Boost"]);

        [TestMethod]
        [DataRow(null)]
        [DataRow(new string[0])]
        public void ResolveNoPathOnAPrimitiveToThatPrimitive(string[]? path)
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), Number.ResolvePath(path));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(new string[0])]
        public void ResolveNoPathOnANullablePrimitiveToThatPrimitiveNullable(string[]? path)
        {
            Assert.AreEqual(new TypePathLeaf(Number, true), new NullableTypeRef(Number).ResolvePath(path));
        }

        [TestMethod]
        public void ResolveNoPathOnAnEnumToTheEnumItself()
        {
            Assert.AreEqual(new TypePathLeaf(Mode, false), Mode.ResolvePath(null));
            Assert.AreEqual(new TypePathLeaf(Mode, true), new NullableTypeRef(Mode).ResolvePath([]));
        }

        [TestMethod]
        public void RefuseNoPathOnAStruct()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath([]));

            StringAssert.Contains(exception.Message, "The empty path ends on the struct 'Meter'");
        }

        [TestMethod]
        public void ResolveAFieldOfAStructAtAPosition()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), Meter().ResolvePath(["phases", "2", "current"]));
        }

        [TestMethod]
        public void ResolveAFieldOfTheRoot()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), Meter().ResolvePath(["frequency"]));
        }

        [TestMethod]
        public void ResolvePositionZero()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), Meter().ResolvePath(["phases", "0", "voltage"]));
        }

        [TestMethod]
        public void RefuseAFieldNotInTheStructNamingIt()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["phases", "2", "curent"]));

            StringAssert.Contains(exception.Message, "'curent' at index 2");
            StringAssert.Contains(exception.Message, "not a field of struct 'Phase'");
        }

        [TestMethod]
        public void MatchFieldNamesCaseSensitively()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["Frequency"]));

            StringAssert.Contains(exception.Message, "'Frequency' at index 0");
        }

        [TestMethod]
        [DataRow("current")]
        [DataRow("02")]
        [DataRow("00")]
        [DataRow("+2")]
        [DataRow("-1")]
        [DataRow(" 2")]
        [DataRow("2 ")]
        [DataRow("")]
        [DataRow("1.0")]
        [DataRow("٢")] // ARABIC-INDIC DIGIT TWO: a digit to char.IsDigit, not to a position
        public void RefuseAnEntryThatIsNotAPositionAtAnArray(string entry)
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["phases", entry, "current"]));

            StringAssert.Contains(exception.Message, $"'{entry}' at index 1");
            StringAssert.Contains(exception.Message, "is not a position");
        }

        [TestMethod]
        public void RefuseAPathThatGoesOnPastAPrimitive()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["frequency", "x"]));

            StringAssert.Contains(exception.Message, "'x' at index 1");
            StringAssert.Contains(exception.Message, "goes on past the primitive Double");
        }

        [TestMethod]
        public void RefuseAPathThatGoesOnPastAnEnum()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Mode.ResolvePath(["Eco"]));

            StringAssert.Contains(exception.Message, "goes on past the enum 'Mode'");
        }

        [TestMethod]
        public void RefuseAPathThatEndsOnAStruct()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["phases", "2"]));

            StringAssert.Contains(exception.Message, "Path [\"phases\",\"2\"] ends on the struct 'Phase'");
        }

        [TestMethod]
        public void RefuseAPathThatEndsOnAnArray()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["phases"]));

            StringAssert.Contains(exception.Message, "Path [\"phases\"] ends on an array");
        }

        [TestMethod]
        public void RefuseANullEntry()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => Meter().ResolvePath(["phases", null!, "current"]));

            StringAssert.Contains(exception.Message, "index 1");
        }

        [TestMethod]
        [DataRow("/properties/phases/items/properties/current", DisplayName = "the leaf")]
        [DataRow("/properties/phases/items", DisplayName = "a field's struct")]
        [DataRow("/properties/phases", DisplayName = "the array")]
        [DataRow("", DisplayName = "the root")]
        public void ResolveToNullableWhenALevelOnThePathIsNullable(string pointer)
        {
            var json = JsonNode.Parse(MeterJson)!;
            MakeNullable(At(json, pointer));

            var leaf = TypeSchemaSerialization.FromJsonSchema(json).Type.ResolvePath(["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, true), leaf);
        }

        [TestMethod]
        public void ResolveToNullableWhenAFieldOnThePathIsNotRequired()
        {
            var json = JsonNode.Parse(MeterJson)!;
            json["required"] = new JsonArray((JsonNode?)"frequency");

            var leaf = TypeSchemaSerialization.FromJsonSchema(json).Type.ResolvePath(["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, true), leaf);
        }

        [TestMethod]
        public void NotMakeALeafNullableForAFieldOffThePath()
        {
            var json = JsonNode.Parse(MeterJson)!;
            json["required"] = new JsonArray((JsonNode?)"phases");
            MakeNullable(At(json, "/properties/phases/items/properties/voltage"));

            var leaf = TypeSchemaSerialization.FromJsonSchema(json).Type.ResolvePath(["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, false), leaf);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ResolveAnEnumLeafToTheEnumItself(bool nullable)
        {
            var leafType = nullable ? new NullableTypeRef(Mode) : (Vion.Contracts.TypeRef.TypeRef)Mode;
            var type = new StructTypeRef("Device", [new StructField("mode", leafType)], ["mode"]);

            Assert.AreEqual(new TypePathLeaf(Mode, nullable), type.ResolvePath(["mode"]));
        }

        [TestMethod]
        public void ResolveTwoPositionsInARowThroughAnArrayOfNullableArrays()
        {
            // The Dale profile refuses an array directly inside an array, but lets a nullable one through.
            const string json = """
                                { "type": "array", "items": { "type": ["array", "null"], "items": { "type": "integer", "format": "int32" } } }
                                """;
            var type = TypeSchemaSerialization.FromJsonSchema(JsonNode.Parse(json)!).Type;

            Assert.AreEqual(new TypePathLeaf(new PrimitiveTypeRef(PrimitiveKind.Int), true), type.ResolvePath(["0", "3"]));
        }

        [TestMethod]
        public void AcceptAPathAsTheContractCarriesIt()
        {
            var parameter = new Automation.Condition.Parameter
                            {
                                Name = "current",
                                Identifier = "a.b.c.meter",
                                Schema = JsonNode.Parse(MeterJson),
                                Path = ["phases", "2", "current"],
                            };

            var leaf = TypeSchemaSerialization.FromJsonSchema(parameter.Schema!).Type.ResolvePath(parameter.Path);

            Assert.AreEqual(new TypePathLeaf(Number, false), leaf);
        }

        [TestMethod]
        public void RefuseANullType()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => ((Vion.Contracts.TypeRef.TypeRef)null!).ResolvePath(null));
        }

        private static Vion.Contracts.TypeRef.TypeRef Meter()
        {
            return TypeSchemaSerialization.FromJsonSchema(JsonNode.Parse(MeterJson)!).Type;
        }

        private static JsonObject At(JsonNode root, string pointer)
        {
            var node = root;
            foreach (var segment in pointer.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                node = node[segment]!;
            }

            return node.AsObject();
        }

        private static void MakeNullable(JsonObject schema)
        {
            schema["type"] = new JsonArray((JsonNode?)schema["type"]!.GetValue<string>(), (JsonNode?)"null");
        }
    }
}
