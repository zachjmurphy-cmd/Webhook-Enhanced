namespace Webhook.Enhanced.Destinations.Fluxer;

/// <summary>
/// Fluxer specific options.
/// </summary>
public class FluxerOption : BaseOption
{
    /// <summary>
    /// Gets or sets the embed color.
    /// </summary>
    public string? EmbedColor { get; set; }

    /// <summary>
    /// Gets or sets the avatar url.
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Gets or sets the webhook username.
    /// </summary>
    public string? Username { get; set; }
}
