# VediSMM .NET SDK

Native .NET 8+ client for all 119 operations of the VediSMM public user API v1. It provides a reusable secure HTTP transport, `Task`/`CancellationToken`, typed exceptions, cursor pagination, finite job polling, streaming, idempotency helpers, and raw-byte webhook verification. Administrative endpoints are intentionally absent.

[Русская документация](README.ru.md) · [English guide](docs/en/guide.md) · [API reference](docs/en/api-reference.md) · [VediSMM API docs](https://vedismm.ru/docs/api)

## Requirements

- .NET 8 or .NET 10 SDK

## Install from the immutable GitHub tag

Until NuGet trusted publishing is configured, build the exact immutable source tag into a local package directory:

```bash
git clone --branch v0.10.0 --depth 1 https://github.com/VediSMM/sdk-dotnet.git
cd sdk-dotnet
dotnet pack src/VediSMM/VediSMM.csproj --configuration Release --output ./artifacts
```

Then add the native package to a consumer project:

```bash
dotnet add package VediSMM --version 0.10.0 --source ../sdk-dotnet/artifacts
```

## Quick start

```csharp
using VediSMM;

using var sdk = new VediSmm(new VediSmmClientOptions
{
    AccessToken = Environment.GetEnvironmentVariable("VEDISMM_ACCESS_TOKEN"),
});

ApiResponse response = await sdk.Accounts.ListAccountsAsync(
    cancellationToken: cancellationToken);
Console.WriteLine(response.Data);
```

Reuse one `VediSmm` instance for the application lifetime. A facade created from options owns and disposes its safe connection pool. A facade created from an existing `VediSmmClient` borrows it and never disposes it.

The facade includes focused `TrackingLinks` and `TrackingAnalytics` services:

```csharp
ApiResponse created = await sdk.TrackingLinks.CreateAsync(
    new Dictionary<string, object?>
    {
        ["destination_url"] = "https://example.com/article?a=1#part",
    },
    CallOptions.WithIdempotencyKey("create-link-1"),
    cancellationToken);
ApiResponse summary = await sdk.TrackingAnalytics.SummaryAsync(
    new Dictionary<string, object?>
    {
        ["from"] = "2026-08-01",
        ["to"] = "2026-08-13",
    },
    cancellationToken: cancellationToken);
```

Destinations remain unchanged strings. Validation, shortening, attribution, and redirects are server-owned. There is intentionally no destination-update method; create a new link for another destination. Disable/archive calls require `CallOptions.WithIfMatch(...)` before any HTTP I/O. Post create/update bodies can explicitly nest `TrackingSettings`; the SDK never injects tracking settings or rewrites post URLs.

## Safety defaults

- production URL is `https://vedismm.ru/api/v1/`;
- redirects are rejected and Bearer credentials never cross origins;
- tokens stay memory-only and are redacted from errors and diagnostic text;
- credential resolution, HTTP work, retries, and body reads share one finite deadline;
- successful and error buffers have strict upper bounds;
- retries are bounded and restricted to idempotent or explicitly idempotent calls;
- `Retry-After`, `Idempotency-Key`, `If-Match`, request IDs, and ETags are preserved;
- uploads can create a fresh stream per retry and downloads can stream to a caller-owned sink;
- webhook signatures use exact raw bytes, HMAC-SHA256, constant-time comparison, timestamp tolerance, and optional atomic replay protection.

See the [guide](docs/en/guide.md) for tracking settings, analytics, authentication, errors, pagination, media, jobs, and webhooks.

## Contract

- API contract: `1.19.0`
- Contract SHA-256: `98c34d9eb8cb976622174f35b2f71ce43f891ccc4463d8a86d3676e234847db9`
- User operations: `119/119`
- License: MIT

## VK photo layout

For a regular VK community post with 2–10 photos and no other media, set the top-level `vk_photo_layout` field to `VkPhotoLayout.Grid` for a grid or `VkPhotoLayout.Carousel` for a carousel. New posts default to `carousel`. Omit the field on PATCH to preserve the saved layout. [Check a draft without publishing](docs/en/guide.md#vk-photo-layout).

## Photos in a VK first comment

Upload JPEG or PNG images with the media upload operation. Pass up to ten media IDs in `first_comment_media_ids` in the JSON body for creating or updating a draft. Use `media_ids` for the post body. Select at least one VK wall destination with native photo upload available and optionally set `first_comment`. VK may process photos during upload. Other eligible destinations receive the text comment. For an update, an empty list clears the images and omission preserves them.

To retain original bytes and metadata in VediSMM storage, set the text multipart field `preserve_original` to `true`.

In `CallOptions.ContentFactory`, add `new StringContent("true")` under the name `preserve_original`.

## Agency clients

The agency service exposes `listAgencyClients`, `inviteAgencyClient` and `revokeAgencyClient` using `agency:read` / `agency:write`. Clients confirm invitations in the web dashboard.

## Share a VK community post to stories

Send `{"account_ids":[42],"content":"News","vk_story":true}` to `POST /posts/constraints` before creating a draft. Replace 42 with a connected VK community account ID. The same optional top-level boolean works for creating or updating a post and for plugin drafts. It defaults to false. On PATCH, omit it to preserve the choice or send false to clear it. Review `options.vk_story` on a post and `vk_story` in preflight before confirming.

After each successful community wall post, a separate story links to that post. It uses the first photo or MP4 attachment, or a text card if there is no media. This includes scheduled posts. Check the story separately if it fails. Do not republish the wall post. Personal pages and standalone stories are excluded.

Use `comments_disabled_for` with `["vk","ok"]` to close comments on selected networks. Omit the first comment there. For a VK carousel, `vk_photo_crops` takes one rectangle per selected photo, for example `[{"media_id":31,"x":0,"y":0,"width":10000,"height":8000}]`. Coordinates start at the top left, in ten-thousandths of each original dimension. Send [] on PATCH to reset either list.

[All 119 operations, parameters, permissions and responses](https://vedismm.ru/docs/api) include VK post analytics and mobile activity, comments, thread details and replies.

## VK community message button

Send `"vk_message_button": true` at the top level of a constraint check or draft request. Connect a community via VK ID, enable its messages and attach 1–10 photos without video. The button opens the chat of the publishing community. Check `options.vk_message_button` in the post response and `vk_message_button` at preflight. Omit the field on PATCH to keep the choice or send `false` to disable it. Obtain fresh approval after changes.

## Audience report

Use `GetAnalyticsAudienceReportAsync` under analytics with `analytics:read`. Example request `GET /api/v1/analytics/audience-report?days=30&limit=20&page=1`. Optionally filter by `network` and `account_id`. Read today's UTC totals from `data.overview` and `groups`, latest account readings from `rows` and 7, 30 or 90 days of history including both boundaries from `series`. While `has_more` is true, increment `page` for more accounts. Never sum page summaries. `null` means unavailable. Changes over 1, 7 and 30 days compare objects measured on both dates.

Use `/analytics/audience-report` for integrations. The `/mobile/audience` endpoint requires a mobile app session.
