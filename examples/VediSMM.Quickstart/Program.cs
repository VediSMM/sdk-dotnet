using System.Text.Json;
using VediSMM;

// Preview a constraints request without an API call.
if (args is ["--photo-layout"])
{
    var body = new
    {
        account_ids = new[] { 42 },
        media_ids = new[] { 101, 102 },
        vk_photo_layout = VkPhotoLayout.Grid,
    };
    Console.WriteLine(JsonSerializer.Serialize(body));
    return;
}

using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(30));
using var sdk = new VediSmm(new VediSmmClientOptions
{
    AccessToken = Environment.GetEnvironmentVariable("VEDISMM_ACCESS_TOKEN"),
});

ApiResponse response = await sdk.Accounts.ListAccountsAsync(
    cancellationToken: cancellation.Token);
Console.WriteLine(response.Data);
