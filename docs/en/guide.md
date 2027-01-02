# VediSMM .NET SDK guide

## Client lifetime and authentication

Create one `VediSmm` facade per application lifetime. The options constructor creates one redirect-denying `SocketsHttpHandler` and owns that connection pool. The constructor accepting a `VediSmmClient` borrows the client, so disposing the facade does not dispose caller-owned state.

Use `AccessToken` for a fixed memory-only token or `TokenProvider` to resolve a rotated token immediately before an authenticated request. They are mutually exclusive. The token provider receives the same finite cancellation deadline as the HTTP exchange.

Authenticated calls send the same in-memory credential through both
`Authorization: Bearer` and VediSMM's `X-API-Token` proxy fallback. The API
gives `Authorization` priority. Both headers are SDK-managed and must never be
logged.

## Calls and cancellation

Every domain operation returns `Task<ApiResponse>` and accepts a `CancellationToken`:

```csharp
var options = new CallOptions
{
    Query = new Dictionary<string, IReadOnlyList<string>>
    {
        ["from"] = new[] { "2026-07-01" },
        ["to"] = new[] { "2026-07-19" },
    },
};
ApiResponse summary = await sdk.Analytics.GetAnalyticsSummaryAsync(options, cancellationToken);
```

Path and query values are percent-encoded by the SDK. Do not pre-encode them. Header names and values are checked for injection, and security-sensitive headers remain SDK-owned.

## Errors

Unsuccessful responses never become normal results:

- `ApiException` preserves status, stable code, redacted detail, validation errors, request ID, and `Retry-After`;
- `RateLimitException` identifies HTTP 429;
- `PreconditionFailedException` identifies HTTP 412;
- `RedirectException`, `RequestTimeoutException`, `TransportException`, and `DecodeException` remain distinct;
- caller cancellation remains `OperationCanceledException`.

Error bodies and successful JSON buffers are bounded. Token-shaped values reflected by a server are removed from all exposed Problem Details fields.

## Idempotency and optimistic concurrency

```csharp
var command = new CallOptions
{
    Path = new Dictionary<string, string> { ["id"] = "42" },
    IdempotencyKey = Idempotency.NewKey(),
    IfMatch = "\"post-v7\"",
    JsonBody = new { version = 7 },
};
ApiResponse job = await sdk.Jobs.PublishPostAsync(command, cancellationToken);
```

The SDK snapshots replayable JSON/raw bodies and retains the same idempotency key across bounded retries. A mutating request without an idempotency guarantee is never retried.

## Cursor pagination

`CursorPager<T>` fetches lazily, passes only the opaque prior cursor to your callback, detects empty/repeated cursors, and propagates cancellation. The callback remains explicit so applications choose their own response model.

## Tracking links and click analytics

`TrackingLinks` exposes create, list, get, disable, and archive. Destination update is deliberately absent because a destination is immutable. Create requires `CallOptions.WithIdempotencyKey(...)`; disable and archive require `CallOptions.WithIfMatch(...)`. These focused methods reject their canonical path/query fields if they are also injected through generic `CallOptions`, while preserving unrelated headers, extensions, deadlines, sinks, and cancellation tokens.

```csharp
ApiResponse link = await sdk.TrackingLinks.CreateAsync(
    new Dictionary<string, object?>
    {
        ["destination_url"] = "https://example.com/raw?a=1#part",
    },
    CallOptions.WithIdempotencyKey("create-link-1"),
    cancellationToken);
await sdk.TrackingLinks.DisableAsync(
    link.Data!.Value.GetProperty("id").GetInt64(),
    CallOptions.WithIfMatch(link.ETag!),
    cancellationToken);
```

`TrackingAnalytics` provides summary, timeseries, links, posts, sources, and geo views. `IterateLinks`, `IteratePosts`, `IterateSources`, and `TrackingLinks.Iterate` use the existing lazy `CursorPager<JsonElement>` convention and preserve opaque cursors. Nullable filter/map values are omitted from query strings. Geo city rows remain the server's privacy-thresholded GeoJSON `FeatureCollection`; coordinates stay `[longitude, latitude]` and the SDK performs no enrichment.

For post create/update JSON, explicitly nest server-owned behavior under `options.tracking`:

```csharp
var options = new PostTrackingRequestOptions
{
    Tracking = new TrackingSettings
    {
        ShortenLinks = false,
        AddSource = false,
    },
};
```

The JSON names are `shorten_links` and `add_source`. Both defaults are false. The SDK never inserts these settings, rewrites URLs, or duplicates server attribution rules.

## Streaming media

Set `ContentFactory` to create a fresh `HttpContent` for every eligible upload attempt. Set `ResponseStream` to stream a successful download into a caller-owned `Stream`; the SDK writes to it but does not dispose it.

## Publication jobs

`JobWaiter` uses a monotonic finite timeout and cooperative polling interval. It returns a succeeded representation, throws `JobFailedException` for failed/cancelled jobs, and starts no background poller.

## Webhooks

Pass the exact raw request bytes, timestamp header, and `v1=` signature to `WebhookVerifier.VerifyAsync`. Verification applies timestamp tolerance, HMAC-SHA256, constant-time comparison, and an optional atomic replay claim. `MemoryReplayStore` is safe within one process; distributed systems should implement `IReplayStore` with a shared atomic store.

## Complete API

See the [API reference](api-reference.md) for every one of the 126 user operations and its required scopes.


## Calendar readiness, CSV import, and publishing recovery

| Operation | SDK |
| --- | --- |
| Readiness | `sdk.Calendar.GetCalendarReadinessAsync` |
| Preview import | `sdk.Calendar.PreviewCalendarImportAsync` |
| Commit import | `sdk.Calendar.CommitCalendarImportAsync` |
| Recover copy | `sdk.Jobs.RecoverPostTargetAsync` |

Fetch calendar readiness for the next seven days to see affected posts and the recommended reconnect action for each account. Look at the per-target status and recovery information when a post has multiple destinations. Successful and uncertain targets are excluded from the recovery workflow.

For CSV import, upload image files to private media first and supply a filename-to-media-ID map together with the CSV text. Inspect the preview rows and resolve blocking errors. To schedule the reviewed batch, submit the same input plus `preview_hash` and a fresh `Idempotency-Key`. A changed preview must be reviewed again. Save the key to replay the same submission after a network interruption.

Use the account connection workflow for authorized reconnection. Once repaired, submit the exact skipped `target_id` to the recovery operation. Include the optional post `version` to detect a stale selection. To recover at a later time, provide a future RFC 3339 `scheduled_at`. Check the returned publication job before treating delivery as complete. See the [REST documentation](https://vedismm.ru/docs/api).

## VK photo layout

The optional string `vk_photo_layout` applies only to regular VK community posts containing 2–10 photos and no other media. Personal profiles, stories and other networks keep their own display rules. New posts default to `carousel`. Use `grid` for a grid.

Send the field alongside `media_ids` in the JSON body for `POST /posts`, `PATCH /posts/{id}`, `POST /posts/constraints` or `POST /plugin-publications/drafts`. Omit it on PATCH to keep the previous choice. To switch back explicitly, use `VkPhotoLayout.Carousel`.

Replace the sample account and photo IDs with your own to check constraints without creating a post.

```csharp
var body = new
{
    account_ids = new[] { 42 },
    media_ids = new[] { 101, 102 },
    vk_photo_layout = VkPhotoLayout.Grid,
};
ApiResponse result = await sdk.Posts.CheckPostConstraintsAsync(
    new CallOptions { JsonBody = body }, cancellationToken);
```

In the API response, read `data.options.vk_photo_layout` for a post and `data.vk_photo_layout` for a plugin preflight. The preflight request uses the saved layout.

## Share a VK community post to stories

Send `{"account_ids":[42],"content":"News","vk_story":true}` to `POST /posts/constraints` before creating a draft. Replace 42 with a connected VK community account ID. The same optional top-level boolean works for creating or updating a post and for plugin drafts. It defaults to false. On PATCH, omit it to preserve the choice or send false to clear it. Review `options.vk_story` on a post and `vk_story` in preflight before confirming.

After each successful community wall post, a separate story links to that post. It uses the first photo or MP4 attachment, or a text card if there is no media. This includes scheduled posts. Check the story separately if it fails. Do not republish the wall post. Personal pages and standalone stories are excluded.

Use `comments_disabled_for` with `["vk","ok"]` to close comments on selected networks. Omit the first comment there. For a VK carousel, `vk_photo_crops` takes one rectangle per selected photo, for example `[{"media_id":31,"x":0,"y":0,"width":10000,"height":8000}]`. Coordinates start at the top left, in ten-thousandths of each original dimension. Send [] on PATCH to reset either list.

[All 126 operations, parameters, permissions and responses](https://vedismm.ru/docs/api) include VK post analytics and mobile activity, comments, thread details and replies.

## VK community message button

Send `"vk_message_button": true` at the top level of a constraint check or draft request. Connect a community via VK ID, enable its messages and attach 1–10 photos without video. The button opens the chat of the publishing community. Check `options.vk_message_button` in the post response and `vk_message_button` at preflight. Omit the field on PATCH to keep the choice or send `false` to disable it. Obtain fresh approval after changes.

## Audience report

Use `GetAnalyticsAudienceReportAsync` under analytics with `analytics:read`. Example request `GET /api/v1/analytics/audience-report?days=30&limit=20&page=1`. Optionally filter by `network` and `account_id`. Read today's UTC totals from `data.overview` and `groups`, latest account readings from `rows` and 7, 30 or 90 days of history including both boundaries from `series`. While `has_more` is true, increment `page` for more accounts. Never sum page summaries. `null` means unavailable. Changes over 1, 7 and 30 days compare objects measured on both dates.

Use `/analytics/audience-report` for integrations. The `/mobile/audience` endpoint requires a mobile app session.

<!-- vedismm:begin -->
## Read-only analytics for one VK community

Use an owner session with `CreatePersonalTokenAsync`. Pass `vk_account_id` from `ListAccountsAsync` and only `analytics:read` in `scopes`. The token permits `getAnalyticsAudienceReport` and `listAnalyticsVkPosts` for that connection only. Omit `account_id` and `group_id`. Use a separate publishing token. [REST examples](https://vedismm.ru/docs/api#vk-analytics-token)

## Agency client sites

Ask the owner to enable ChatGPT and API under agency access. In the agency client list choose Site token. Use it as the server-side Bearer token for this site only. Isolate configuration per client. Check destinations and start with a draft. Reset stored destination, project and post IDs when switching clients. Stop queued retries after revocation and obtain a new token after renewed consent. Never send credentials to chat or browser code.

## Connecting VK and limiting access to one community

For `StartAccountConnectionAsync` use `accounts:write`, a new `Idempotency-Key` and `{"network":"vk","mode":"manual","credentials":{"access_token":"<community key>","community":"club123"}}`. VediSMM verifies ownership and wall permission. Omit `community` to infer the owner from the key. Use VK ID for video.

To restrict an integration, pass the VediSMM connection ID from `ListAccountsAsync` as `vk_account_id` in `CreatePersonalTokenAsync`. With this token send `{"account_ids":[42],"content":"Draft"}` to `CreatePostDraftAsync`. Replace 42 with your connection ID. For HTTP 403 `community_token_restricted`, check the destination and use only files uploaded with this token. [Verify without publishing](https://vedismm.ru/docs/api#vk-community-token)

All integrations in a workspace share 120 requests per minute and 3000 per hour. On HTTP 429, wait for `Retry-After`.

## Threads

When Threads is available, use OAuth. Read `token_expires_at` and `recommended_action` from `ListAccountsAsync`. For `reconnect`, ask the owner to sign in again. Check the job and the individual target for publication confirmation. A container ID alone cannot confirm success. If the outcome is unknown, check the profile before retrying.

## RSS and Atom

Use an owner token with `posts:read` to call `POST /api/v1/rss/preview`. Include the source ID and current version for edits. Show examples, mode, schedule and targets. After approval send the same settings and single-use `preview_token` within 15 minutes to `POST /api/v1/rss/sources` or `PUT /api/v1/rss/sources/{id}`. Existing entries are skipped. Writes require `posts:write`, `posts:publish` and a fresh Idempotency-Key per action. Reuse the key only to retry the same request after transport failure. To pause, send JSON containing `version` to `POST /api/v1/rss/sources/{id}/pause`. On conflict read the source again and confirm changes.
<!-- vedismm:end -->
