using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Leal.Core;

namespace Leal;

[Serializable]
public record ListCardsResponseItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Apple Wallet layout: 'store_card' (the classic layout) or 'poster' (iOS 27 full-bleed artwork; iPhones on iOS 26 or earlier show the store card)
    /// </summary>
    [JsonPropertyName("apple_pass_style")]
    public required string ApplePassStyle { get; set; }

    /// <summary>
    /// ISO 8601 timestamp when the card was archived, or null if active
    /// </summary>
    [JsonPropertyName("archived_at")]
    public required string ArchivedAt { get; set; }

    /// <summary>
    /// Up to two extra front-of-pass fields
    /// </summary>
    [JsonPropertyName("auxiliary_fields")]
    public IEnumerable<string> AuxiliaryFields { get; set; } = new List<string>();

    /// <summary>
    /// Hex colour for the card background (e.g. '#6B4226')
    /// </summary>
    [JsonPropertyName("card_color")]
    public required string CardColor { get; set; }

    /// <summary>
    /// ISO 8601 creation timestamp
    /// </summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; set; }

    /// <summary>
    /// Number of customer card instances issued
    /// </summary>
    [JsonPropertyName("customer_cards_count")]
    public required int CustomerCardsCount { get; set; }

    /// <summary>
    /// ISO 8601 timestamp when the card expires, or null if it does not expire
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required string ExpiresAt { get; set; }

    /// <summary>
    /// Up to two buttons: Featured Actions under the iOS 27 poster, and links under the pass in Google Wallet
    /// </summary>
    [JsonPropertyName("featured_actions")]
    public IEnumerable<string> FeaturedActions { get; set; } = new List<string>();

    /// <summary>
    /// How the logo sits on Google Wallet: 'round' (the square icon in a circle, with the store name) or 'wide' (the logo in place of the circle and store name)
    /// </summary>
    [JsonPropertyName("google_logo_style")]
    public required string GoogleLogoStyle { get; set; }

    [JsonPropertyName("google_wallet")]
    public required ListCardsResponseItemGoogleWallet GoogleWallet { get; set; }

    /// <summary>
    /// Optional header text displayed on the card
    /// </summary>
    [JsonPropertyName("header_text")]
    public required string HeaderText { get; set; }

    /// <summary>
    /// Unique card ID
    /// </summary>
    [JsonPropertyName("id")]
    public required int Id { get; set; }

    /// <summary>
    /// Number of stamps pre-filled on new customer cards (0 to stamps_required - 1)
    /// </summary>
    [JsonPropertyName("initial_stamps")]
    public required int InitialStamps { get; set; }

    /// <summary>
    /// Card name (e.g. 'Coffee Loyalty Card')
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Language of the wording Leal puts on wallet passes ('Stamps', 'Next reward' and so on): 'en', 'de', 'es', 'fr', 'it', 'ja' or 'pt'. Null means English. Text you supply (header, fields, rewards) is never translated
    /// </summary>
    [JsonPropertyName("pass_language")]
    public required string PassLanguage { get; set; }

    /// <summary>
    /// What the wallet pass QR holds: 'link' (the customer's invite link with the card code after the #, readable by the Leal scanner and by `search`) or 'code' (the bare card code). Cards created before referrals use 'code'
    /// </summary>
    [JsonPropertyName("qr_style")]
    public required string QrStyle { get; set; }

    /// <summary>
    /// Stamps the invited friend gets when the referral pays out
    /// </summary>
    [JsonPropertyName("referee_stamps")]
    public required double RefereeStamps { get; set; }

    /// <summary>
    /// Whether customers can invite friends from the back of their pass. A referral pays out when the store first stamps the friend's card for a visit (a scan, or the API/POS), never for signing up
    /// </summary>
    [JsonPropertyName("referrals_enabled")]
    public required bool ReferralsEnabled { get; set; }

    /// <summary>
    /// Stamps the inviting customer gets when the referral pays out
    /// </summary>
    [JsonPropertyName("referrer_stamps")]
    public required double ReferrerStamps { get; set; }

    /// <summary>
    /// Number of rewards defined for this card
    /// </summary>
    [JsonPropertyName("rewards_count")]
    public required int RewardsCount { get; set; }

    /// <summary>
    /// Whether wallet passes show the member name field
    /// </summary>
    [JsonPropertyName("show_member_field")]
    public required bool ShowMemberField { get; set; }

    /// <summary>
    /// Whether wallet passes show the stamps-to-reward field
    /// </summary>
    [JsonPropertyName("show_stamps_to_reward_field")]
    public required bool ShowStampsToRewardField { get; set; }

    /// <summary>
    /// Hex colour for stamp backgrounds
    /// </summary>
    [JsonPropertyName("stamp_background_color")]
    public required string StampBackgroundColor { get; set; }

    /// <summary>
    /// Hex colour for stamp icons
    /// </summary>
    [JsonPropertyName("stamp_color")]
    public required string StampColor { get; set; }

    /// <summary>
    /// Icon used for stamps (e.g. 'coffee', 'heart', 'star')
    /// </summary>
    [JsonPropertyName("stamp_icon")]
    public required string StampIcon { get; set; }

    /// <summary>
    /// Number of stamps needed to complete the card (1–21)
    /// </summary>
    [JsonPropertyName("stamps_required")]
    public required int StampsRequired { get; set; }

    /// <summary>
    /// Hex colour for the strip (when strip_type is 'color')
    /// </summary>
    [JsonPropertyName("strip_color")]
    public required string StripColor { get; set; }

    /// <summary>
    /// Opacity (0–100) of the strip background over the card colour, for a colour, an uploaded image or a preset alike. 100 renders the colour or image exactly as supplied; lower values let the card colour show through
    /// </summary>
    [JsonPropertyName("strip_opacity")]
    public required double StripOpacity { get; set; }

    /// <summary>
    /// Preset strip image identifier (when strip_type is 'preset')
    /// </summary>
    [JsonPropertyName("strip_preset")]
    public required string StripPreset { get; set; }

    /// <summary>
    /// Strip image type: 'color', 'image', or 'preset'
    /// </summary>
    [JsonPropertyName("strip_type")]
    public required string StripType { get; set; }

    /// <summary>
    /// Hex colour for card text
    /// </summary>
    [JsonPropertyName("text_color")]
    public required string TextColor { get; set; }

    /// <summary>
    /// ISO 8601 last-update timestamp
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; set; }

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
