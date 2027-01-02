# .NET SDK API reference

All 126 user operations are exposed as asynchronous `Task<ApiResponse>` methods. Pass `CallOptions` and a `CancellationToken`; administrative methods are intentionally absent.

## System

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.System.GetOpenApiAsync(options, cancellationToken)` | `GET` | `/openapi.json` | — |
| `sdk.System.PingAsync(options, cancellationToken)` | `GET` | `/ping` | — |

## Auth

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Auth.ForgotPasswordAsync(options, cancellationToken)` | `POST` | `/auth/forgot-password` | — |
| `sdk.Auth.LoginAsync(options, cancellationToken)` | `POST` | `/auth/login` | — |
| `sdk.Auth.LogoutAsync(options, cancellationToken)` | `POST` | `/auth/logout` | `profile:read` |
| `sdk.Auth.LogoutAllAsync(options, cancellationToken)` | `POST` | `/auth/logout-all` | `profile:read` |
| `sdk.Auth.RefreshAsync(options, cancellationToken)` | `POST` | `/auth/refresh` | — |
| `sdk.Auth.RegisterAsync(options, cancellationToken)` | `POST` | `/auth/register` | — |
| `sdk.Auth.ResendVerificationAsync(options, cancellationToken)` | `POST` | `/auth/email/resend` | — |
| `sdk.Auth.ResetPasswordAsync(options, cancellationToken)` | `POST` | `/auth/reset-password` | — |
| `sdk.Auth.VerifyEmailAsync(options, cancellationToken)` | `POST` | `/auth/email/verify` | — |

## Profile

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Profile.ChangePasswordAsync(options, cancellationToken)` | `PUT` | `/me/password` | `profile:write` |
| `sdk.Profile.DeleteMeAsync(options, cancellationToken)` | `DELETE` | `/me` | `profile:write` |
| `sdk.Profile.GetMeAsync(options, cancellationToken)` | `GET` | `/me` | `profile:read` |
| `sdk.Profile.UpdateMeAsync(options, cancellationToken)` | `PATCH` | `/me` | `profile:write` |

## Sessions

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Sessions.GetSessionAsync(options, cancellationToken)` | `GET` | `/sessions/{id}` | `profile:read` |
| `sdk.Sessions.ListSessionsAsync(options, cancellationToken)` | `GET` | `/sessions` | `profile:read` |
| `sdk.Sessions.RevokeSessionAsync(options, cancellationToken)` | `DELETE` | `/sessions/{id}` | `profile:write` |

## Agency

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Agency.InviteAgencyClientAsync(options, cancellationToken)` | `POST` | `/agency/clients` | `agency:write` |
| `sdk.Agency.ListAgencyClientsAsync(options, cancellationToken)` | `GET` | `/agency/clients` | `agency:read` |
| `sdk.Agency.RevokeAgencyClientAsync(options, cancellationToken)` | `DELETE` | `/agency/clients/{id}` | `agency:write` |

## Audit

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Audit.ListAuditEventsAsync(options, cancellationToken)` | `GET` | `/audit-events` | `profile:read` |

## Personal tokens

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.PersonalTokens.CreatePersonalTokenAsync(options, cancellationToken)` | `POST` | `/personal-tokens` | `profile:write` |
| `sdk.PersonalTokens.GetPersonalTokenAsync(options, cancellationToken)` | `GET` | `/personal-tokens/{id}` | `profile:read` |
| `sdk.PersonalTokens.ListPersonalTokensAsync(options, cancellationToken)` | `GET` | `/personal-tokens` | `profile:read` |
| `sdk.PersonalTokens.RevokePersonalTokenAsync(options, cancellationToken)` | `DELETE` | `/personal-tokens/{id}` | `profile:write` |
| `sdk.PersonalTokens.RotatePersonalTokenAsync(options, cancellationToken)` | `POST` | `/personal-tokens/{id}/rotate` | `profile:write` |
| `sdk.PersonalTokens.UpdatePersonalTokenAsync(options, cancellationToken)` | `PATCH` | `/personal-tokens/{id}` | `profile:write` |

## Preferences

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Preferences.CreateContentTemplateAsync(options, cancellationToken)` | `POST` | `/me/templates` | `profile:write` |
| `sdk.Preferences.DeleteContentTemplateAsync(options, cancellationToken)` | `DELETE` | `/me/templates/{id}` | `profile:write` |
| `sdk.Preferences.GetContentTemplateAsync(options, cancellationToken)` | `GET` | `/me/templates/{id}` | `profile:read` |
| `sdk.Preferences.GetSignaturesAsync(options, cancellationToken)` | `GET` | `/me/signatures` | `profile:read` |
| `sdk.Preferences.ListContentTemplatesAsync(options, cancellationToken)` | `GET` | `/me/templates` | `profile:read` |
| `sdk.Preferences.ReplaceSignaturesAsync(options, cancellationToken)` | `PUT` | `/me/signatures` | `profile:write` |
| `sdk.Preferences.UpdateContentTemplateAsync(options, cancellationToken)` | `PATCH` | `/me/templates/{id}` | `profile:write` |

## Networks

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Networks.GetNetworkAsync(options, cancellationToken)` | `GET` | `/networks/{key}` | `networks:read` |
| `sdk.Networks.ListNetworksAsync(options, cancellationToken)` | `GET` | `/networks` | `networks:read` |

## Connections

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Connections.CancelAccountConnectionAsync(options, cancellationToken)` | `DELETE` | `/connection-sessions/{id}` | `accounts:write` |
| `sdk.Connections.ConfirmAccountConnectionAsync(options, cancellationToken)` | `POST` | `/connection-sessions/{id}/confirm` | `accounts:write` |
| `sdk.Connections.GetAccountConnectionAsync(options, cancellationToken)` | `GET` | `/connection-sessions/{id}` | `accounts:read` |
| `sdk.Connections.StartAccountConnectionAsync(options, cancellationToken)` | `POST` | `/connection-sessions` | `accounts:write` |

## Accounts

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Accounts.CheckCommentAttachmentCapabilitiesAsync(options, cancellationToken)` | `POST` | `/accounts/{id}/comment-attachment-capabilities` | `accounts:read` |
| `sdk.Accounts.DisconnectAccountAsync(options, cancellationToken)` | `DELETE` | `/accounts/{id}` | `accounts:write` |
| `sdk.Accounts.GetAccountAsync(options, cancellationToken)` | `GET` | `/accounts/{id}` | `accounts:read` |
| `sdk.Accounts.ListAccountsAsync(options, cancellationToken)` | `GET` | `/accounts` | `accounts:read` |
| `sdk.Accounts.VerifyAccountAsync(options, cancellationToken)` | `POST` | `/accounts/{id}/verify` | `accounts:write` |

## Groups

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Groups.CreateGroupAsync(options, cancellationToken)` | `POST` | `/groups` | `groups:write` |
| `sdk.Groups.DeleteGroupAsync(options, cancellationToken)` | `DELETE` | `/groups/{id}` | `groups:write` |
| `sdk.Groups.GetGroupAsync(options, cancellationToken)` | `GET` | `/groups/{id}` | `groups:read` |
| `sdk.Groups.ListGroupsAsync(options, cancellationToken)` | `GET` | `/groups` | `groups:read` |
| `sdk.Groups.ReplaceGroupAccountsAsync(options, cancellationToken)` | `PUT` | `/groups/{id}/accounts` | `groups:write` |
| `sdk.Groups.UpdateGroupAsync(options, cancellationToken)` | `PATCH` | `/groups/{id}` | `groups:write` |

## Media

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Media.DeleteMediaAsync(options, cancellationToken)` | `DELETE` | `/media/{id}` | `media:write` |
| `sdk.Media.GetMediaAsync(options, cancellationToken)` | `GET` | `/media/{id}` | `media:read` |
| `sdk.Media.GetMediaContentAsync(options, cancellationToken)` | `GET` | `/media/{id}/content` | `media:read` |
| `sdk.Media.GetSignedMediaContentAsync(options, cancellationToken)` | `GET` | `/media-content` | — |
| `sdk.Media.ListMediaAsync(options, cancellationToken)` | `GET` | `/media` | `media:read` |
| `sdk.Media.UploadMediaAsync(options, cancellationToken)` | `POST` | `/media` | `media:write` |

## Posts

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Posts.CheckPostConstraintsAsync(options, cancellationToken)` | `POST` | `/posts/constraints` | `posts:read` |
| `sdk.Posts.CreatePostDraftAsync(options, cancellationToken)` | `POST` | `/posts` | `posts:write` |
| `sdk.Posts.DeletePostDraftAsync(options, cancellationToken)` | `DELETE` | `/posts/{id}` | `posts:write` |
| `sdk.Posts.GetPostAsync(options, cancellationToken)` | `GET` | `/posts/{id}` | `posts:read` |
| `sdk.Posts.ListPostsAsync(options, cancellationToken)` | `GET` | `/posts` | `posts:read` |
| `sdk.Posts.SchedulePostAsync(options, cancellationToken)` | `POST` | `/posts/{id}/schedule` | `posts:publish` |
| `sdk.Posts.UnschedulePostAsync(options, cancellationToken)` | `POST` | `/posts/{id}/unschedule` | `posts:publish` |
| `sdk.Posts.UpdatePostDraftAsync(options, cancellationToken)` | `PATCH` | `/posts/{id}` | `posts:write` |

## Publication jobs

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Jobs.DeletePostEverywhereAsync(options, cancellationToken)` | `POST` | `/posts/{id}/delete-everywhere` | `posts:publish` |
| `sdk.Jobs.GetPublicationJobAsync(options, cancellationToken)` | `GET` | `/jobs/{job_id}` | `jobs:read` |
| `sdk.Jobs.ListPublicationJobsAsync(options, cancellationToken)` | `GET` | `/jobs` | `jobs:read` |
| `sdk.Jobs.PublishPostAsync(options, cancellationToken)` | `POST` | `/posts/{id}/publish` | `posts:publish` |
| `sdk.Jobs.RecoverPostTargetAsync(options, cancellationToken)` | `POST` | `/posts/{id}/recover` | `posts:publish` |
| `sdk.Jobs.RetryPostTargetsAsync(options, cancellationToken)` | `POST` | `/posts/{id}/retry` | `posts:publish` |

## Calendar

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Calendar.CommitCalendarImportAsync(options, cancellationToken)` | `POST` | `/calendar/import/commit` | `posts:publish`, `posts:write` |
| `sdk.Calendar.CreateRssSourceAsync(options, cancellationToken)` | `POST` | `/rss/sources` | `posts:publish`, `posts:write` |
| `sdk.Calendar.DeleteRssSourceAsync(options, cancellationToken)` | `DELETE` | `/rss/sources/{id}` | `posts:publish`, `posts:write` |
| `sdk.Calendar.GetCalendarReadinessAsync(options, cancellationToken)` | `GET` | `/calendar/readiness` | `calendar:read` |
| `sdk.Calendar.GetRssSourceAsync(options, cancellationToken)` | `GET` | `/rss/sources/{id}` | `posts:read` |
| `sdk.Calendar.ListCalendarEventsAsync(options, cancellationToken)` | `GET` | `/calendar` | `calendar:read` |
| `sdk.Calendar.ListRssSourcesAsync(options, cancellationToken)` | `GET` | `/rss/sources` | `posts:read` |
| `sdk.Calendar.PauseRssSourceAsync(options, cancellationToken)` | `POST` | `/rss/sources/{id}/pause` | `posts:publish`, `posts:write` |
| `sdk.Calendar.PreviewCalendarImportAsync(options, cancellationToken)` | `POST` | `/calendar/import/preview` | `posts:read` |
| `sdk.Calendar.PreviewRssSourceAsync(options, cancellationToken)` | `POST` | `/rss/preview` | `posts:read` |
| `sdk.Calendar.UpdateRssSourceAsync(options, cancellationToken)` | `PUT` | `/rss/sources/{id}` | `posts:publish`, `posts:write` |

## Projects

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Projects.ArchiveProjectAsync(options, cancellationToken)` | `DELETE` | `/projects/{project_id}` | `projects:write` |
| `sdk.Projects.AttachProjectAssetAsync(options, cancellationToken)` | `POST` | `/projects/{project_id}/assets` | `media:write`, `projects:write` |
| `sdk.Projects.CreateProjectAsync(options, cancellationToken)` | `POST` | `/projects` | `projects:write` |
| `sdk.Projects.GetProjectAsync(options, cancellationToken)` | `GET` | `/projects/{project_id}` | `projects:read` |
| `sdk.Projects.ListProjectsAsync(options, cancellationToken)` | `GET` | `/projects` | `projects:read` |
| `sdk.Projects.UpdateProjectAsync(options, cancellationToken)` | `PATCH` | `/projects/{project_id}` | `projects:write` |

## Plugin publications

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.PluginPublications.CreatePluginPublicationDraftAsync(options, cancellationToken)` | `POST` | `/plugin-publications/drafts` | `posts:write` |
| `sdk.PluginPublications.PreflightPluginPublicationAsync(options, cancellationToken)` | `POST` | `/plugin-publications/{id}/preflight` | `posts:read` |
| `sdk.PluginPublications.PublishPluginPublicationAsync(options, cancellationToken)` | `POST` | `/plugin-publications/{id}/publish` | `posts:publish` |
| `sdk.PluginPublications.SchedulePluginPublicationAsync(options, cancellationToken)` | `POST` | `/plugin-publications/{id}/schedule` | `posts:publish` |

## Analytics

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Analytics.GetAnalyticsAudienceAsync(options, cancellationToken)` | `GET` | `/analytics/audience` | `analytics:read` |
| `sdk.Analytics.GetAnalyticsAudienceReportAsync(options, cancellationToken)` | `GET` | `/analytics/audience-report` | `analytics:read` |
| `sdk.Analytics.GetAnalyticsNetworksAsync(options, cancellationToken)` | `GET` | `/analytics/networks` | `analytics:read` |
| `sdk.Analytics.GetAnalyticsSummaryAsync(options, cancellationToken)` | `GET` | `/analytics/summary` | `analytics:read` |
| `sdk.Analytics.GetAnalyticsTimeseriesAsync(options, cancellationToken)` | `GET` | `/analytics/timeseries` | `analytics:read` |
| `sdk.Analytics.ListAnalyticsPostsAsync(options, cancellationToken)` | `GET` | `/analytics/posts` | `analytics:read` |
| `sdk.Analytics.ListAnalyticsVkPostsAsync(options, cancellationToken)` | `GET` | `/analytics/vk-posts` | `analytics:read` |

## Mobile

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Mobile.GetMobileActivityAsync(options, cancellationToken)` | `GET` | `/mobile/activity` | `analytics:read`, `tracking:read` |
| `sdk.Mobile.GetMobileAudienceAsync(options, cancellationToken)` | `GET` | `/mobile/audience` | `analytics:read` |
| `sdk.Mobile.GetMobileThreadAsync(options, cancellationToken)` | `GET` | `/mobile/comments/{id}` | `posts:read` |
| `sdk.Mobile.ListMobileCommentsAsync(options, cancellationToken)` | `GET` | `/mobile/comments` | `posts:read` |
| `sdk.Mobile.RespondMobileThreadAsync(options, cancellationToken)` | `POST` | `/mobile/comments/{id}` | `posts:publish`, `posts:read` |

## Webhooks

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.Webhooks.CreateWebhookAsync(options, cancellationToken)` | `POST` | `/webhooks` | `webhooks:write` |
| `sdk.Webhooks.DeleteWebhookAsync(options, cancellationToken)` | `DELETE` | `/webhooks/{webhook_id}` | `webhooks:write` |
| `sdk.Webhooks.GetWebhookAsync(options, cancellationToken)` | `GET` | `/webhooks/{webhook_id}` | `webhooks:read` |
| `sdk.Webhooks.GetWebhookDeliveryAsync(options, cancellationToken)` | `GET` | `/webhooks/{webhook_id}/deliveries/{delivery_id}` | `webhooks:read` |
| `sdk.Webhooks.ListWebhookDeliveriesAsync(options, cancellationToken)` | `GET` | `/webhooks/{webhook_id}/deliveries` | `webhooks:read` |
| `sdk.Webhooks.ListWebhooksAsync(options, cancellationToken)` | `GET` | `/webhooks` | `webhooks:read` |
| `sdk.Webhooks.RetryWebhookDeliveryAsync(options, cancellationToken)` | `POST` | `/webhooks/{webhook_id}/deliveries/{delivery_id}/retry` | `webhooks:write` |
| `sdk.Webhooks.RotateWebhookSecretAsync(options, cancellationToken)` | `POST` | `/webhooks/{webhook_id}/rotate-secret` | `webhooks:write` |
| `sdk.Webhooks.TestWebhookAsync(options, cancellationToken)` | `POST` | `/webhooks/{webhook_id}/test` | `webhooks:write` |
| `sdk.Webhooks.UpdateWebhookAsync(options, cancellationToken)` | `PATCH` | `/webhooks/{webhook_id}` | `webhooks:write` |

## Tracking links

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.TrackingLinks.ArchiveAsync(id, options, cancellationToken)` | `POST` | `/tracking-links/{id}/archive` | `tracking:write` |
| `sdk.TrackingLinks.CreateAsync(request, options, cancellationToken)` | `POST` | `/tracking-links` | `tracking:write` |
| `sdk.TrackingLinks.DisableAsync(id, options, cancellationToken)` | `POST` | `/tracking-links/{id}/disable` | `tracking:write` |
| `sdk.TrackingLinks.GetAsync(id, options, cancellationToken)` | `GET` | `/tracking-links/{id}` | `tracking:read` |
| `sdk.TrackingLinks.ListAsync(query, options, cancellationToken)` | `GET` | `/tracking-links` | `tracking:read` |

## Tracking analytics

| SDK method | HTTP | Path | Scopes |
| --- | --- | --- | --- |
| `sdk.TrackingAnalytics.GeoAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/geo` | `tracking:read` |
| `sdk.TrackingAnalytics.SummaryAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/summary` | `tracking:read` |
| `sdk.TrackingAnalytics.TimeseriesAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/timeseries` | `tracking:read` |
| `sdk.TrackingAnalytics.LinksAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/links` | `tracking:read` |
| `sdk.TrackingAnalytics.PostsAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/posts` | `tracking:read` |
| `sdk.TrackingAnalytics.SourcesAsync(filter, options, cancellationToken)` | `GET` | `/tracking-analytics/sources` | `tracking:read` |
