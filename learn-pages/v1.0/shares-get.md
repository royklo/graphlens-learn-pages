---
ms.date: 2024-03-13T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Access shared items - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Access a shared [DriveItem](resources/driveitem) or a collection of shared items by using a **shareId** or sharing URL.

To use a sharing URL with this API, your app needs to transform the URL into a sharing token.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.ReadWrite | Files.ReadWrite.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Files.ReadWrite | Files.ReadWrite.All |
| Application | Files.ReadWrite.All | Sites.ReadWrite.All |

## HTTP request

```http
GET /shares/{shareIdOrEncodedSharingUrl}
```

### Path parameters

| Parameter Name | Value | Description |
| --- | --- | --- |
| **shareIdOrEncodedSharingUrl** | `string` | Required. A sharing token as returned by the API or a properly encoded sharing URL. |

### Encoding sharing URLs

To encode a sharing URL, use the following logic:

1. First, use base64 encode the URL.
2. Convert the base64 encoded result to [unpadded base64url format](https://en.wikipedia.org/wiki/Base64) by removing `=` characters from the end of the value, replacing `/` with `_` and `+` with `-`.)
3. Append `u!` to be beginning of the string.

As an example, to encode a URL in C#:

```csharp
string sharingUrl = "https://onedrive.live.com/redir?resid=1231244193912!12&authKey=1201919!12921!1";
string base64Value = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(sharingUrl));
string encodedUrl = "u!" + base64Value.TrimEnd('=').Replace('/','_').Replace('+','-');
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Prefer | Optional. String. Set to one of the `prefer` values documented below. |

### Prefer header values

| Name | Description |
| --- | --- |
| redeemSharingLink | If the **shareIdOrEncodedSharingUrl** is a sharing link, grant the caller durable access to the item |
| redeemSharingLinkIfNecessary | Same as redeemSharingLink, but access is only guaranteed to be granted for the duration of this request |

redeemSharingLink should be considered equivalent to the caller navigating to the sharing link the browser (accepting the sharing gesture), whereas redeemSharingLinkIfNecessary is intended for scenarios where the intention is simply to peek at the link's metadata.

## Response

If successful, this method returns a `200 OK` response code and a [sharedDriveItem](resources/shareddriveitem) resource in the response body.

## Example

### Request

The following example shows a request to retrieve a shared item:

# [HTTP](#tab/http)
```msgraph
GET /shares/{shareIdOrEncodedSharingUrl}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "B64397C8-07AE-43E4-920E-32BFB4331A5B",
  "name": "contoso project.docx",
  "owner": {
    "user": {
      "id": "98E88F1C-F8DC-47CC-A406-C090248B30E5",
      "displayName": "Ryan Gregg"
    }
  }
}
```

## Access the shared item directly

While the [**SharedDriveItem**](resources/shareddriveitem) contains some useful information, most apps want to directly access the shared [DriveItem](resources/driveitem). The **SharedDriveItem** resource includes a **root** and **items** relationships that can access content within the scope of the shared item.

## Example (single file)

### Request

By requesting the **driveItem** relationship, the **DriveItem** that was shared will be returned.

# [HTTP](#tab/http)
```msgraph
GET /shares/{shareIdOrUrl}/driveItem
```

---

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "9FFFDB3C-5B87-4062-9606-1B008CA88E44",
  "name": "contoso project.docx",
  "eTag": "2246BD2D-7811-4660-BD0F-1CF36133677B,1",
  "file": {},
  "size": 109112
}
```

## Example (shared folder)

### Request

By requesting the **driveItem** relationship and expanding the **children** collection, the **DriveItem** that was shared will be returned along with the files within the shared folder.

# [HTTP](#tab/http)
```msgraph
GET /shares/{shareIdOrUrl}/driveItem?$expand=children
```

---

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "9FFFDB3C-5B87-4062-9606-1B008CA88E44",
  "name": "Contoso Project",
  "eTag": "2246BD2D-7811-4660-BD0F-1CF36133677B,1",
  "folder": {},
  "size": 10911212,
  "children": [
    {
      "id": "AFBBDD79-868E-452D-AD4D-24697D4A4044",
      "name": "Propsoal.docx",
      "file": {},
      "size": 19001
    },
    {
      "id": "A91FE90A-2F2C-4EE6-B412-C4FFBA3F71A6",
      "name": "Update to Proposal.docx",
      "file": {},
      "size": 91001
    }
  ]
}
```

## Error Responses

Read the [Error Responses](/en-us/graph/errors) article for more information about how errors are returned.

## Remarks

- For OneDrive for Business and SharePoint, the Shares API always requires authentication and can't be used to access anonymously shared content without a user context.

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/shares-get?view=graph-rest-beta&accept=text/markdown)
