---
ms.date: 2024-07-08T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List cloudClipboard items - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [cloudClipboardItem](resources/cloudclipboarditem) objects and their properties for a user. This API only allows you to get [cloudClipboardItem](resources/cloudclipboarditem) objects for:

- The signed-in user's own [cloudClipboardItem](resources/cloudclipboarditem) objects.
- An app on behalf of the user if the user grants delegated access to it.

This API doesn't support using another user's credentials to get a [cloudClipboardItem](resources/cloudclipboarditem) for a user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | UserCloudClipboard.Read | Not available. |
| Delegated (personal Microsoft account) | UserCloudClipboard.Read | Not available. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /me/cloudClipboard/items
```

## Optional query parameters

This method supports `$skipToken`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

`$skipToken` is a token returned in the `@odata.nextLink` URL in the response of the previous List request, which indicates that there are more [cloudClipboardItem](resources/cloudclipboarditem) objects to fetch for the user.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Prefer | odata.maxpagesize={x}. Optional. Specifies a preferred integer {x} page size for paginated results. Acceptable values are 1 to 200, inclusive. If not specified in the header, the default page size is 110. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudClipboardItem](resources/cloudclipboarditem) objects in the response body.

### Errors

In addition to [general errors](/en-us/graph/errors) that apply to Microsoft Graph, some error conditions are specific to the Cloud Clipboard API.

| Status code | Status message | Description |
| --- | --- | --- |
| 400 | Bad request | The request is malformed or incorrect, such as invalid page size or invalid `$skipToken` value. |
| 403 | Forbidden | The caller can't perform the action. It indicates that the user has not consented to share [cloudClipboardItem](resources/cloudclipboarditem). |
| 409 | Conflict | The current state conflicts with what the request expects. It usually indicates that the user isn't eligible for the cloud clipboard feature because they don't have at least two devices authenticated through multi-factor authentication during the sign-in process. |
| 429 | Too many requests | The request rate limit has been exceeded. Wait for the time specified in the `Retry-After` header and try again. |

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/cloudClipboard/items
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudClipboardItem",
      "id": "292bcf2f-b37e-49d0-8882-1e33dd5c2273",
      "payloads": [
        {
          "@odata.type": "microsoft.graph.cloudClipboardItemPayload",
          "content": "aGVsbG8sIHdvcmxkIQ==",
          "formatName": "TextBase64"
        }
      ],
      "createdDateTime": "2023-08-10T16:56:25.413Z",
      "lastModifiedDateTime": "2022-06-06T17:04:58.000Z",
      "expirationDateTime": "2023-08-11T04:56:25.387Z"
    }
  ],
  "@odata.nextLink": "https://graph.microsoft.com/beta/me/cloudClipboard/items?$skiptoken=lastModifiedDateTime%20le%202024-01-31T01:14:29.675Z"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/cloudclipboardroot-list-items?view=graph-rest-1.0&accept=text/markdown)
