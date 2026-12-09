using System;
using System.Text.Json.Nodes;
using Vion.Contracts.Events.CloudToMesh.Automations;
using Vion.Contracts.TypeRef;

namespace Vion.Contracts.Test.TypeRef
{
    [TestClass]
    public class TypePathShould
    {
        // Meter { frequency: number, phases: Phase[] }, Phase { voltage: number, current: number }; every field required,
        // nothing nullable.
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

        // Every way the levels nest: a struct in a struct in a struct, an array of primitives and one of enums in a struct,
        // an array of structs that holds another array of structs, and arrays of nullable arrays — of numbers inside a
        // struct inside an array, and of structs at the root's field. Every field required; only the inner arrays nullable.
        private const string SiteJson = """
                                        {
                                          "type": "object", "title": "Site", "additionalProperties": false,
                                          "properties": {
                                            "location": {
                                              "type": "object", "title": "Location", "additionalProperties": false,
                                              "properties": {
                                                "address": {
                                                  "type": "object", "title": "Address", "additionalProperties": false,
                                                  "properties": { "city": { "type": "string" } },
                                                  "required": ["city"]
                                                },
                                                "coordinates": { "type": "array", "items": { "type": "number" } }
                                              },
                                              "required": ["address", "coordinates"]
                                            },
                                            "tags": { "type": "array", "items": { "type": "string", "title": "Mode", "enum": ["Eco", "Boost"] } },
                                            "meters": {
                                              "type": "array",
                                              "items": {
                                                "type": "object", "title": "Meter", "additionalProperties": false,
                                                "properties": {
                                                  "id": { "type": "string", "format": "uuid" },
                                                  "phases": {
                                                    "type": "array",
                                                    "items": {
                                                      "type": "object", "title": "Phase", "additionalProperties": false,
                                                      "properties": {
                                                        "current": { "type": "number" },
                                                        "mode": { "type": "string", "title": "Mode", "enum": ["Eco", "Boost"] }
                                                      },
                                                      "required": ["current", "mode"]
                                                    }
                                                  },
                                                  "readings": { "type": "array", "items": { "type": ["array", "null"], "items": { "type": "number" } } }
                                                },
                                                "required": ["id", "phases", "readings"]
                                              }
                                            },
                                            "grid": {
                                              "type": "array",
                                              "items": {
                                                "type": ["array", "null"],
                                                "items": {
                                                  "type": "object", "title": "Cell", "additionalProperties": false,
                                                  "properties": { "load": { "type": "integer", "format": "int32" } },
                                                  "required": ["load"]
                                                }
                                              }
                                            }
                                          },
                                          "required": ["location", "tags", "meters", "grid"]
                                        }
                                        """;

        private static readonly PrimitiveTypeRef Number = new(PrimitiveKind.Double);

        private static readonly EnumTypeRef Mode = new("Mode", ["Eco", "Boost"]);

        [TestMethod]
        [DataRow(null)]
        [DataRow(new string[0])]
        public void ResolveNoPathOnAPrimitiveToThatPrimitive(string[]? path)
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), ResolveIn(Number, path));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(new string[0])]
        public void ResolveNoPathOnANullablePrimitiveToThatPrimitiveNullable(string[]? path)
        {
            Assert.AreEqual(new TypePathLeaf(Number, true), ResolveIn(new NullableTypeRef(Number), path));
        }

        [TestMethod]
        public void ResolveNoPathOnAnEnumToTheEnumItself()
        {
            Assert.AreEqual(new TypePathLeaf(Mode, false), ResolveIn(Mode, null));
            Assert.AreEqual(new TypePathLeaf(Mode, true), ResolveIn(new NullableTypeRef(Mode), []));
        }

        [TestMethod]
        public void RefuseNoPathOnAStruct()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), []));

            StringAssert.Contains(exception.Message, "The empty path ends on the struct 'Meter'");
        }

        [TestMethod]
        public void ResolveAFieldOfAStructAtAPosition()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), TypePath.Resolve(Meter(), ["phases", "2", "current"]));
        }

        [TestMethod]
        public void ResolveAFieldOfTheRoot()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), TypePath.Resolve(Meter(), ["frequency"]));
        }

        [TestMethod]
        public void ResolvePositionZero()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), TypePath.Resolve(Meter(), ["phases", "0", "voltage"]));
        }

        [TestMethod]
        public void ResolveTheLargestPosition()
        {
            Assert.AreEqual(new TypePathLeaf(Number, false), TypePath.Resolve(Meter(), ["phases", "2147483647", "voltage"]));
        }

        [TestMethod]
        public void RefuseAFieldNotInTheStructNamingIt()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["phases", "2", "curent"]));

            StringAssert.Contains(exception.Message, "'curent' at index 2");
            StringAssert.Contains(exception.Message, "not a field of struct 'Phase'");
        }

        [TestMethod]
        public void MatchFieldNamesCaseSensitively()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["Frequency"]));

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
        [DataRow("2147483648")] // int.MaxValue + 1: no array or list has an index this large
        [DataRow("99999999999")]
        [DataRow("٢")] // ARABIC-INDIC DIGIT TWO: a digit to char.IsDigit, not to a position
        public void RefuseAnEntryThatIsNotAPositionAtAnArray(string entry)
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["phases", entry, "current"]));

            StringAssert.Contains(exception.Message, $"'{entry}' at index 1");
            StringAssert.Contains(exception.Message, "is not a position");
        }

        [TestMethod]
        public void RefuseAPathThatGoesOnPastAPrimitive()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["frequency", "x"]));

            StringAssert.Contains(exception.Message, "'x' at index 1");
            StringAssert.Contains(exception.Message, "goes on past the primitive Double");
        }

        [TestMethod]
        public void RefuseAPathThatGoesOnPastAnEnum()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => ResolveIn(Mode, ["Eco"]));

            StringAssert.Contains(exception.Message, "goes on past the enum 'Mode'");
        }

        [TestMethod]
        public void RefuseAPathThatEndsOnAStruct()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["phases", "2"]));

            StringAssert.Contains(exception.Message, "Path [\"phases\",\"2\"] ends on the struct 'Phase'");
        }

        [TestMethod]
        public void RefuseAPathThatEndsOnAnArray()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["phases"]));

            StringAssert.Contains(exception.Message, "Path [\"phases\"] ends on an array");
        }

        [TestMethod]
        public void RefuseANullEntry()
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Meter(), ["phases", null!, "current"]));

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

            var leaf = TypePath.Resolve(json, ["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, true), leaf);
        }

        [TestMethod]
        public void ResolveToNullableWhenAFieldOnThePathIsNotRequired()
        {
            var json = JsonNode.Parse(MeterJson)!;
            json["required"] = new JsonArray((JsonNode?)"frequency");

            var leaf = TypePath.Resolve(json, ["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, true), leaf);
        }

        [TestMethod]
        public void NotMakeALeafNullableForAFieldOffThePath()
        {
            var json = JsonNode.Parse(MeterJson)!;
            json["required"] = new JsonArray((JsonNode?)"phases");
            MakeNullable(At(json, "/properties/phases/items/properties/voltage"));

            var leaf = TypePath.Resolve(json, ["phases", "2", "current"]);

            Assert.AreEqual(new TypePathLeaf(Number, false), leaf);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ResolveAnEnumLeafToTheEnumItself(bool nullable)
        {
            var leafType = nullable ? new NullableTypeRef(Mode) : (Vion.Contracts.TypeRef.TypeRef)Mode;
            var type = new StructTypeRef("Device", [new StructField("mode", leafType)], ["mode"]);

            Assert.AreEqual(new TypePathLeaf(Mode, nullable), ResolveIn(type, ["mode"]));
        }

        [TestMethod]
        public void ResolveTwoPositionsInARowThroughAnArrayOfNullableArrays()
        {
            // The Dale profile refuses an array directly inside an array, but lets a nullable one through.
            const string json = """
                                { "type": "array", "items": { "type": ["array", "null"], "items": { "type": "integer", "format": "int32" } } }
                                """;
            Assert.AreEqual(new TypePathLeaf(new PrimitiveTypeRef(PrimitiveKind.Int), true), TypePath.Resolve(JsonNode.Parse(json)!, ["0", "3"]));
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

            var leaf = TypePath.Resolve(parameter.Schema!, parameter.Path);

            Assert.AreEqual(new TypePathLeaf(Number, false), leaf);
        }

        [TestMethod]
        [DataRow("location/address/city", "String", false, DisplayName = "struct > struct > struct > leaf")]
        [DataRow("location/coordinates/1", "Double", false, DisplayName = "struct > struct > array > leaf")]
        [DataRow("tags/4", "Mode", false, DisplayName = "struct > array of enums")]
        [DataRow("meters/0/id", "Guid", false, DisplayName = "struct > array > struct > leaf")]
        [DataRow("meters/3/phases/1/current", "Double", false, DisplayName = "array > struct > array > struct > leaf")]
        [DataRow("meters/3/phases/1/mode", "Mode", false, DisplayName = "array > struct > array > struct > enum")]
        [DataRow("meters/0/readings/2/5", "Double", true, DisplayName = "array > struct > array > nullable array > leaf")]
        [DataRow("grid/1/2/load", "Int", true, DisplayName = "array > nullable array > struct > leaf")]
        public void ResolveThroughEveryNesting(string path, string leaf, bool nullable)
        {
            var expected = leaf == "Mode" ? Mode : (Vion.Contracts.TypeRef.TypeRef)new PrimitiveTypeRef(Enum.Parse<PrimitiveKind>(leaf));

            Assert.AreEqual(new TypePathLeaf(expected, nullable), TypePath.Resolve(Site(), path.Split('/')));
        }

        [TestMethod]
        [DataRow("location/address", "ends on the struct 'Address'")]
        [DataRow("location/coordinates", "ends on an array")]
        [DataRow("meters/3/phases/1", "ends on the struct 'Phase'")]
        [DataRow("meters/0/readings/2", "ends on an array")]
        [DataRow("grid/1", "ends on an array")]
        [DataRow("location/address/town", "'town' at index 2 of path")]
        [DataRow("meters/3/phases/1/curent", "'curent' at index 4 of path")]
        [DataRow("meters/0/phases/x/current", "'x' at index 3 of path")]
        [DataRow("grid/1/load", "'load' at index 2 of path")]
        [DataRow("location/coordinates/1/x", "goes on past the primitive Double")]
        [DataRow("meters/3/phases/1/mode/Eco", "goes on past the enum 'Mode'")]
        public void RefuseAWrongPathThroughEveryNesting(string path, string message)
        {
            var exception = Assert.ThrowsExactly<InvalidTypePathException>(() => TypePath.Resolve(Site(), path.Split('/')));

            StringAssert.Contains(exception.Message, message);
        }

        [TestMethod]
        public void RefuseANullSchema()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => TypePath.Resolve(null!, null));
        }

        [TestMethod]
        public void LeaveASchemaTheParserRefusesToTheParser()
        {
            Assert.ThrowsExactly<InvalidSchemaException>(() => TypePath.Resolve(JsonNode.Parse("{\"type\":\"nope\"}")!, null));
        }

        private static JsonNode Site()
        {
            return JsonNode.Parse(SiteJson)!;
        }

        private static JsonNode Meter()
        {
            return JsonNode.Parse(MeterJson)!;
        }

        // Cases built from the type model go through the JSON a caller would hold.
        private static TypePathLeaf ResolveIn(Vion.Contracts.TypeRef.TypeRef type, string[]? path)
        {
            return TypePath.Resolve(TypeSchema.Of(type).ToJsonSchema(), path);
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
