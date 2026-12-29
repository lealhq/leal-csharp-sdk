using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Leal.Core;

namespace Leal;

[JsonConverter(
    typeof(CreateCardsRequestCardPassLanguage.CreateCardsRequestCardPassLanguageSerializer)
)]
[Serializable]
public readonly record struct CreateCardsRequestCardPassLanguage : IStringEnum
{
    public static readonly CreateCardsRequestCardPassLanguage En = new(Values.En);

    public static readonly CreateCardsRequestCardPassLanguage De = new(Values.De);

    public static readonly CreateCardsRequestCardPassLanguage Es = new(Values.Es);

    public static readonly CreateCardsRequestCardPassLanguage Fr = new(Values.Fr);

    public static readonly CreateCardsRequestCardPassLanguage It = new(Values.It);

    public static readonly CreateCardsRequestCardPassLanguage Ja = new(Values.Ja);

    public static readonly CreateCardsRequestCardPassLanguage Pt = new(Values.Pt);

    public CreateCardsRequestCardPassLanguage(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static CreateCardsRequestCardPassLanguage FromCustom(string value)
    {
        return new CreateCardsRequestCardPassLanguage(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(CreateCardsRequestCardPassLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreateCardsRequestCardPassLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreateCardsRequestCardPassLanguage value) => value.Value;

    public static explicit operator CreateCardsRequestCardPassLanguage(string value) => new(value);

    internal class CreateCardsRequestCardPassLanguageSerializer
        : JsonConverter<CreateCardsRequestCardPassLanguage>
    {
        public override CreateCardsRequestCardPassLanguage Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new CreateCardsRequestCardPassLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateCardsRequestCardPassLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreateCardsRequestCardPassLanguage ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new CreateCardsRequestCardPassLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateCardsRequestCardPassLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string En = "en";

        public const string De = "de";

        public const string Es = "es";

        public const string Fr = "fr";

        public const string It = "it";

        public const string Ja = "ja";

        public const string Pt = "pt";
    }
}
