using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Leal.Core;

namespace Leal;

[Serializable]
public record UpdateCardsRequestCard : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Apple Wallet layout. 'poster' is iOS 27's full-bleed layout; older iPhones show the store card. Defaults to 'store_card'
    /// </summary>
    [JsonPropertyName("apple_pass_style")]
    public UpdateCardsRequestCardApplePassStyle? ApplePassStyle { get; set; }

    /// <summary>
    /// Up to two extra front-of-pass fields. Blank values are ignored.
    /// </summary>
    [JsonPropertyName("auxiliary_fields")]
    public IEnumerable<string>? AuxiliaryFields { get; set; }

    /// <summary>
    /// Hex colour for the card background
    /// </summary>
    [JsonPropertyName("card_color")]
    public string? CardColor { get; set; }

    /// <summary>
    /// Card expiry timestamp (ISO 8601)
    /// </summary>
    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>
    /// Up to two buttons, shown as Featured Actions under the iOS 27 poster and as links in Google Wallet. Send an empty array to remove them.
    /// </summary>
    [JsonPropertyName("featured_actions")]
    public IEnumerable<string>? FeaturedActions { get; set; }

    /// <summary>
    /// How the logo sits on Google Wallet. Defaults to 'round'
    /// </summary>
    [JsonPropertyName("google_logo_style")]
    public UpdateCardsRequestCardGoogleLogoStyle? GoogleLogoStyle { get; set; }

    /// <summary>
    /// Optional header text displayed on the card
    /// </summary>
    [JsonPropertyName("header_text")]
    public string? HeaderText { get; set; }

    /// <summary>
    /// Pre-filled stamps (must be &gt;= 0 and &lt; stamps_required)
    /// </summary>
    [JsonPropertyName("initial_stamps")]
    public int? InitialStamps { get; set; }

    /// <summary>
    /// Card name
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Language of the wording Leal puts on wallet passes. Send null for the default, English. Changing it refreshes installed passes without notifying customers
    /// </summary>
    [JsonPropertyName("pass_language")]
    public UpdateCardsRequestCardPassLanguage? PassLanguage { get; set; }

    /// <summary>
    /// What the wallet pass QR holds. Changing it refreshes installed passes; passes still showing the old QR keep scanning
    /// </summary>
    [JsonPropertyName("qr_style")]
    public UpdateCardsRequestCardQrStyle? QrStyle { get; set; }

    /// <summary>
    /// Stamps the invited friend gets (&gt;= 0 and &lt; stamps_required)
    /// </summary>
    [JsonPropertyName("referee_stamps")]
    public double? RefereeStamps { get; set; }

    /// <summary>
    /// Let customers invite friends from the back of their pass. Installed passes are refreshed, as for any card change
    /// </summary>
    [JsonPropertyName("referrals_enabled")]
    public bool? ReferralsEnabled { get; set; }

    /// <summary>
    /// Stamps the inviting customer gets (&gt;= 0 and &lt; stamps_required)
    /// </summary>
    [JsonPropertyName("referrer_stamps")]
    public double? ReferrerStamps { get; set; }

    /// <summary>
    /// Whether wallet passes show the member name field
    /// </summary>
    [JsonPropertyName("show_member_field")]
    public bool? ShowMemberField { get; set; }

    /// <summary>
    /// Whether wallet passes show the stamps-to-reward field
    /// </summary>
    [JsonPropertyName("show_stamps_to_reward_field")]
    public bool? ShowStampsToRewardField { get; set; }

    /// <summary>
    /// Hex colour for stamp backgrounds
    /// </summary>
    [JsonPropertyName("stamp_background_color")]
    public string? StampBackgroundColor { get; set; }

    /// <summary>
    /// Hex colour for stamp icons
    /// </summary>
    [JsonPropertyName("stamp_color")]
    public string? StampColor { get; set; }

    /// <summary>
    /// Stamp icon identifier
    /// </summary>
    [JsonPropertyName("stamp_icon")]
    public string? StampIcon { get; set; }

    /// <summary>
    /// Number of stamps needed (1–21)
    /// </summary>
    [JsonPropertyName("stamps_required")]
    public int? StampsRequired { get; set; }

    /// <summary>
    /// Hex colour for the strip
    /// </summary>
    [JsonPropertyName("strip_color")]
    public string? StripColor { get; set; }

    /// <summary>
    /// Opacity (0–100) of the strip background over the card colour. 100 renders the colour or image exactly as supplied
    /// </summary>
    [JsonPropertyName("strip_opacity")]
    public double? StripOpacity { get; set; }

    /// <summary>
    /// Preset strip image identifier
    /// </summary>
    [JsonPropertyName("strip_preset")]
    public string? StripPreset { get; set; }

    /// <summary>
    /// Strip image type
    /// </summary>
    [JsonPropertyName("strip_type")]
    public string? StripType { get; set; }

    /// <summary>
    /// Hex colour for card text
    /// </summary>
    [JsonPropertyName("text_color")]
    public string? TextColor { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
