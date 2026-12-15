using System.Text.Json;
using System.Text.Json.Serialization;

namespace VediSMM;

/// <summary>
/// Display mode for 2–10 photos in a regular VK community post.
/// Set <c>vk_photo_layout</c> at the top level. Omit it from a patch to keep the saved layout.
/// </summary>
[JsonConverter(typeof(VkPhotoLayoutConverter))]
public enum VkPhotoLayout
{
    /// <summary>Default for new posts.</summary>
    Carousel,

    /// <summary>Display the photos in a grid.</summary>
    Grid,
}

internal sealed class VkPhotoLayoutConverter : JsonStringEnumConverter<VkPhotoLayout>
{
    public VkPhotoLayoutConverter()
        : base(JsonNamingPolicy.CamelCase, allowIntegerValues: false)
    {
    }
}
