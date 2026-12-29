using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Leal.Core;

namespace Leal;

[JsonConverter(
    typeof(UpdateCardsRequestCardPassLanguage.UpdateCardsRequestCardPassLanguageSerializer)
)]
[Serializable]
public readonly record struct UpdateCardsRequestCardPassLanguage : IStringEnum
{
    public static readonly UpdateCardsRequestCardPassLanguage En = new(Values.En);

    public static readonly UpdateCardsRequestCardPassLanguage De = new(Values.De);

    public static readonly UpdateCardsRequestCardPassLanguage Es = new(Values.Es);

    public static readonly UpdateCardsRequestCardPassLanguage Fr = new(Values.Fr);

    public static readonly UpdateCardsRequestCardPassLanguage It = new(Values.It);

    public static readonly UpdateCardsRequestCardPassLanguage Ja = new(Values.Ja);

    public static readonly UpdateCardsRequestCardPassLanguage Pt = new(Values.Pt);

    public UpdateCardsRequestCardPassLanguage(string value)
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
    public static UpdateCardsRequestCardPassLanguage FromCustom(string value)
    {
        return new UpdateCardsRequestCardPassLanguage(value);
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

    public static bool operator ==(UpdateCardsRequestCardPassLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateCardsRequestCardPassLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateCardsRequestCardPassLanguage value) => value.Value;

    public static explicit operator UpdateCardsRequestCardPassLanguage(string value) => new(value);

    internal class UpdateCardsRequestCardPassLanguageSerializer
        : JsonConverter<UpdateCardsRequestCardPassLanguage>
    {
        public override UpdateCardsRequestCardPassLanguage Read(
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
            return new UpdateCardsRequestCardPassLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateCardsRequestCardPassLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateCardsRequestCardPassLanguage ReadAsPropertyName(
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
            return new UpdateCardsRequestCardPassLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateCardsRequestCardPassLanguage value,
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
