# Changelog

## [0.9.1] - 2026-12-23

- Sync OpenAPI 1.17.1 and document VK community key verification, scoped drafts and workspace rate limits.

## [0.9.0] - 2026-12-20

- Add GetAnalyticsAudienceReportAsync for per-network and per-account audience totals, changes and history (analytics:read, OpenAPI 1.17.0).

## [0.8.0] - 2026-12-17

- Support the opt-in VK community message button via `vk_message_button` in OpenAPI 1.13.0.

## [0.7.0] - 2026-12-16

- Support optional linked VK community stories, comment controls and carousel photo crops.
- Sync all 117 OpenAPI 1.12.0 operations including VK analytics and four mobile endpoints.

## [0.6.0] - 2026-12-15

- Added `VkPhotoLayout` for VK community posts with 2–10 photos. Choose `grid` or `carousel` and omit the field on PATCH to keep the saved layout.
- Synchronized all 112 user operations with OpenAPI 1.9.0.

## [0.5.0] - 2026-12-07

- Added agency client listing, invitation delivery and revocation.
- Adopted the canonical OpenAPI 1.8.0 contract with 112 operations.

## [0.4.0] - 2026-12-06

- Sync the SDK operation catalog with VediSMM API contract 1.6.0.
- Document posting JPEG and PNG photo attachments to the first comment on a VK wall post.

## 0.3.0 — 2026-12-03

- Synchronized the public API operation catalog, including projects and agent publication operations.
- Added calendar readiness, CSV validation and commit, and recovery of individual skipped publication targets.

## 0.2.0 — 2026-08-15

- Added immutable tracking-link create/list/get/disable/archive services and lazy cursor iteration; destination update remains intentionally absent.
- Added all six tracking-analytics endpoints, nullable JSON-map filters, GeoJSON preservation, and lazy link/post/source pagers.
- Added immutable `CallOptions` factories/composition with pre-I/O `Idempotency-Key` and `If-Match` validation and reserved-filter protection.
- Added canonical post `TrackingSettings` and `PostTrackingRequestOptions` without client-side URL rewriting or injected defaults.
- Synchronized generated sources and documentation with API contract 1.1.0: 94 operations and generic ETag/service-unavailable capabilities.

## 0.1.1 — 2026-07-20

- Send authenticated credentials through both `Authorization: Bearer` and the API's `X-API-Token` proxy fallback.
- Reserve `X-API-Token` so custom headers cannot replace the SDK-managed credential.

## 0.1.0 — 2026-07-19

- Added all 83 public user API v1 operations across 17 native services.
- Added secure reusable HTTP transport, strict deadlines, bounded safe retries, streaming, typed Problem Details, and transport metadata.
- Added cursor pagination, publication job polling, UUID v4 idempotency keys, and raw-byte webhook verification with replay protection.
- Added English and Russian documentation, package artifacts, contract verification, analyzers, coverage gates, and .NET 8/10 CI.
