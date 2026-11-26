---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 99dd012a69f9cfabe98fd10b6ca31be5dd089589
---

# driveItem: preview - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

This action allows you to obtain short-lived embeddable URLs for an item in order to render a temporary preview.

If you want to obtain long-lived embeddable links, use the [createLink](driveitem-createlink) API instead.

Note

The **preview** action is currently only available on SharePoint and OneDrive for Business.

Caution

The preview URL is intended for the caller's own use and shouldn't be shared with other users. The preview renders on behalf of the calling identity, and anyone who accesses the URL acts as the caller with the caller's permissions. This is particularly important in application permission scenarios where your app has `read-write` access to the file but you intend to provide end users with `read-only` access. In such cases, take precautions such as restricting DOM access to page internals and obtaining the preview URL using an application identity with read-only access.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.Read | Files.Read.All, Files.ReadWrite, Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Files.Read.All | Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |

Note

SharePoint Embedded requires the `FileStorageContainer.Selected` permission to access the content of the container. This permission is different from the ones mentioned previously. In addition to Microsoft Graph permissions, your app must have the necessary [container type permissions](/en-us/sharepoint/dev/embedded/development/auth#container-type-application-permissions) to call this API. For more information, see [SharePoint Embedded authentication and authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth).

## HTTP request

```http
POST /drives/{driveId}/items/{itemId}/preview
POST /groups/{groupId}/drive/items/{itemId}/preview
POST /me/drive/items/{itemId}/preview
POST /sites/{siteId}/drive/items/{itemId}/preview
POST /users/{userId}/drive/items/{itemId}/preview
POST /shares/{shareId}/driveItem/preview
```

## Request body

The body of the request defines properties of the embeddable URL your application is requesting. The request should be a JSON object with the following properties.

| Name | Type | Description |
| --- | --- | --- |
| viewer | string | Optional. Preview app to use. `onedrive` or `office`. If null, a suitable viewer will be chosen automatically. **Deprecated**; will be removed on September 28, 2026. |
| chromeless | Boolean | Optional. If `true` (default), the embedded view will not include any controls. **Deprecated**; will be removed on September 28, 2026. |
| allowEdit | Boolean | Optional. If `true`, the file can be edited from the embedded UI. **Deprecated**; will be removed on September 28, 2026. |
| page | string/number | Optional. Page number of document to start at, if applicable. Specified as string for future use cases around file types such as ZIP. |
| zoom | number | Optional. Zoom level to start at, if applicable. |

## Response

```json
{
    "getUrl": "https://www.onedrive.com/embed?foo=bar&bar=baz",
    "postParameters": "param1=value&param2=another%20value",
    "postUrl": "https://www.onedrive.com/embed_by_post"
}
```

The response will be a JSON object containing the following properties:

| Name | Type | Description |
| --- | --- | --- |
| getUrl | string | URL suitable for embedding using HTTP GET (iframes, etc.) |
| postUrl | string | URL suitable for embedding using HTTP POST (form post, JS, etc.) |
| postParameters | string | POST parameters to include if using postUrl |

Either getUrl, postUrl, or both might be returned depending on the current state of embed support for the specified options.

postParameters is a string formatted as `application/x-www-form-urlencoded`, and if performing a POST to the postUrl the content-type should be set accordingly. For example:

```
POST https://www.onedrive.com/embed_by_post
Content-Type: application/x-www-form-urlencoded

param1=value&param2=another%20value
```

### Viewers

> 
> **Note:** This parameter is deprecated and will not be made available on the v1.0 endpoint. It will be removed from the beta endpoint on September 28, 2026. Call **preview** without this parameter.

The following values are allowed for the **viewer** parameter.

| Type value | Description |
| --- | --- |
| (null) | Chooses an appropriate app for rendering the file. In most cases this will use the `onedrive` previewer, but may vary by file type. |
| `onedrive` | Use the OneDrive previewer app to render the file. |
| `office` | Use the web version of Office to render the file. Only valid for Office documents. |

### Chrome vs chromeless

> 
> **Note:** This parameter is deprecated and will not be made available on the v1.0 endpoint. It will be removed from the beta endpoint on September 28, 2026. Call **preview** without this parameter.

If `chromeless` is true, the preview will be a bare rendering of the file. Otherwise, there may be additional toolbars/buttons displayed for interacting with the document/view.

### View/edit

> 
> **Note:** This parameter is deprecated and will not be made available on the v1.0 endpoint. It will be removed from the beta endpoint on September 28, 2026. Call **preview** without this parameter.

If `allowEdit` is true, the document can be modified by user interaction with the embedded preview. This capability may not be available for all preview apps or file types.

### Page/zoom

The `page` and `zoom` options might not be available for all preview apps, but will be applied if the preview app supports it.

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/driveitem-preview?view=graph-rest-1.0&accept=text/markdown)
