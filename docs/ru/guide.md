# Руководство по VediSMM SDK для .NET

## Жизненный цикл клиента и аутентификация

Создавайте один фасад `VediSmm` на время жизни приложения. Конструктор с настройками создаёт собственный `SocketsHttpHandler` с запрещёнными перенаправлениями и владеет пулом соединений. Конструктор с готовым `VediSmmClient` заимствует клиент, поэтому освобождение фасада не уничтожает состояние вызывающей стороны.

`AccessToken` хранит фиксированный токен только в памяти, а `TokenProvider` получает актуальный токен непосредственно перед защищённым запросом. Эти параметры взаимоисключающие. Провайдер получает тот же конечный токен отмены, что и HTTP-обмен.

Авторизованные запросы передают один credential через `Authorization: Bearer`
и proxy-fallback VediSMM `X-API-Token`; API отдаёт приоритет стандартному
заголовку. Оба заголовка управляются SDK и не должны логироваться.

## Вызовы и отмена

Каждая доменная операция возвращает `Task<ApiResponse>` и принимает `CancellationToken`:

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

Значения пути и query кодируются SDK — предварительно кодировать их не нужно. Имена и значения заголовков проверяются от инъекций, а чувствительные заголовки остаются под управлением SDK.

## Ошибки

Неуспешный HTTP-ответ никогда не маскируется под нормальный результат:

- `ApiException` сохраняет статус, стабильный код, очищенное описание, ошибки валидации, ID запроса и `Retry-After`;
- `RateLimitException` соответствует HTTP 429;
- `PreconditionFailedException` соответствует HTTP 412;
- `RedirectException`, `RequestTimeoutException`, `TransportException` и `DecodeException` различаются;
- отмена вызывающей стороны остаётся `OperationCanceledException`.

Размер тел ошибок и успешного JSON ограничен. Если сервер отразит токен в Problem Details, SDK удалит его из всех доступных полей.

## Идемпотентность и оптимистичная блокировка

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

SDK фиксирует повторяемые JSON/raw-тела и сохраняет один ключ идемпотентности при ограниченных повторах. Изменяющий запрос без гарантии идемпотентности повторно не отправляется.

## Курсорная пагинация

`CursorPager<T>` загружает страницы лениво, передаёт callback только непрозрачный предыдущий курсор, выявляет пустые и повторные курсоры и распространяет отмену. Модель ответа остаётся под контролем приложения.

## Трекинговые ссылки и аналитика кликов

`TrackingLinks` поддерживает создание, список, получение, отключение и архивацию. Обновления destination намеренно нет, потому что адрес неизменяем. Создание требует `CallOptions.WithIdempotencyKey(...)`, а отключение и архивация — `CallOptions.WithIfMatch(...)`. Специализированные методы отклоняют канонические path/query-поля, если их одновременно подмешали через общий `CallOptions`, но сохраняют остальные заголовки, расширения, дедлайны, sink и токены отмены.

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

`TrackingAnalytics` предоставляет summary, timeseries, links, posts, sources и geo. Методы `IterateLinks`, `IteratePosts`, `IterateSources` и `TrackingLinks.Iterate` используют существующий ленивый `CursorPager<JsonElement>` и сохраняют непрозрачные cursor. Nullable-значения фильтров/JSON-карт не попадают в query. Городские данные остаются privacy-thresholded GeoJSON `FeatureCollection` сервера; координаты имеют порядок `[longitude, latitude]`, локального enrichment в SDK нет.

Для JSON создания/обновления публикации явно вложите серверные настройки в `options.tracking`:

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

JSON-поля называются `shorten_links` и `add_source`, оба по умолчанию равны false. SDK не добавляет эти настройки сам, не переписывает URL и не дублирует серверные правила атрибуции.

## Потоковая передача медиа

`ContentFactory` создаёт новый `HttpContent` для каждой допустимой попытки загрузки. `ResponseStream` направляет успешное скачивание в поток вызывающей стороны; SDK пишет в поток, но не освобождает его.

## Задания публикации

`JobWaiter` использует монотонный конечный таймаут и отменяемый интервал опроса. Он возвращает успешное представление, выдаёт `JobFailedException` для неуспешного/отменённого задания и не запускает фоновых опросчиков.

## Вебхуки

Передавайте точные исходные байты запроса, заголовок времени и подпись `v1=` в `WebhookVerifier.VerifyAsync`. Проверка включает допуск времени, HMAC-SHA256, сравнение за постоянное время и необязательную атомарную защиту от повторов. `MemoryReplayStore` безопасен в одном процессе; распределённая система должна реализовать `IReplayStore` поверх общего атомарного хранилища.

## Полный API

Все 112 пользовательские операции и необходимые права перечислены в [справочнике API](api-reference.md).


## Проверка расписания, импорт CSV и восстановление публикаций

| Операция | SDK |
| --- | --- |
| Проверка расписания | `sdk.Calendar.GetCalendarReadinessAsync` |
| Предпросмотр импорта | `sdk.Calendar.PreviewCalendarImportAsync` |
| Запись импорта | `sdk.Calendar.CommitCalendarImportAsync` |
| Восстановление копии | `sdk.Jobs.RecoverPostTargetAsync` |

Проверка календаря за ближайшие семь дней показывает конкретные публикации под риском и действие по каждому подключению. Проверяйте состояние и данные восстановления каждой копии в постах с несколькими целями. Успешные и неопределённые отправки исключаются из восстановления.

Для импорта CSV сначала загрузите изображения в медиатеку. Передайте текст CSV и соответствие имён файлов ID загруженных изображений. Проверьте строки предпросмотра и исправьте блокирующие ошибки. Для записи в расписание передайте те же входные данные, `preview_hash` и новый `Idempotency-Key`. Изменившийся предпросмотр требует повторной проверки. Сохраняйте ключ для точного повтора запроса после обрыва связи.

Переподключение выполняется через штатный сценарий авторизации. После восстановления передайте точный `target_id` пропущенной копии. Необязательная версия поста `version` защищает от устаревшего выбора. Для отправки позже укажите будущее `scheduled_at` в формате RFC 3339. Проверяйте статус задания перед тем, как считать копию опубликованной. [Документация REST API](https://vedismm.ru/docs/api).

## Вид фотографий ВКонтакте

Необязательное строковое поле `vk_photo_layout` действует только для обычных записей в сообществах ВКонтакте с 2–10 фотографиями без других медиа. На личных страницах, в историях и других соцсетях действуют собственные правила отображения. По умолчанию для новых записей выбрана карусель (`carousel`). Для сетки укажите `grid`.

Передайте поле рядом с `media_ids` в теле запроса `POST /posts`, `PATCH /posts/{id}`, `POST /posts/constraints` или `POST /plugin-publications/drafts`. Если пропустить поле в PATCH, прежний выбор сохранится. Чтобы вернуться к карусели, передайте `VkPhotoLayout.Carousel`.

Подставьте ID подключения и загруженных фотографий, чтобы проверить ограничения без создания записи.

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

В ответе API выбранный вид фотографий хранится в `data.options.vk_photo_layout` для записи и в `data.vk_photo_layout` для предварительной проверки плагина. Проверка использует сохранённый выбор.
