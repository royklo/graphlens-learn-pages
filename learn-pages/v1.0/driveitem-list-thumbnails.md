---
ms.date: 2017-09-10T00:00:00.0000000Z
updated_at: 2026-02-10T01:18:00.0000000Z
git_commit_id: 347b1352d79dfa671f8b1ef3f06f484893cd06bb
---

# Retrieve thumbnails for a file or folder - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Retrieve a collection of [ThumbnailSet](resources/thumbnailset) resources for a [DriveItem](resources/driveitem) resource.

A DriveItem can be represented by zero or more [ThumbnailSet](resources/thumbnailset) resources. Each **thumbnailSet** can have one or more [**thumbnail**](resources/thumbnail) objects, which are images that represent the item. For example, a **thumbnailSet** may include **thumbnail** objects, such as common ones including `small`, `medium`, or `large`.

There are many ways to work with thumbnails on OneDrive. Here are the most common ones:

- Enumerate available thumbnails for an item
- Retrieve a single thumbnail for an item
- Retrieve thumbnail content
- Retrieve thumbnails for multiple items in a single request
- Retrieve custom thumbnail sizes
- Upload a custom thumbnail for an item
- Determine if a custom uploaded thumbnail exists

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.Read | Files.Read.All, Files.ReadWrite, Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Files.Read | Files.Read.All, Files.ReadWrite, Files.ReadWrite.All |
| Application | Files.Read.All | Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |

Note

SharePoint Embedded requires the `FileStorageContainer.Selected` permission to access the content of the container. This permission is different from the ones mentioned previously. In addition to Microsoft Graph permissions, your app must have the necessary [container type permissions](/en-us/sharepoint/dev/embedded/development/auth#container-type-application-permissions) to call this API. For more information, see [SharePoint Embedded authentication and authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth).

## HTTP request

```http
GET /drives/{drive-id}/items/{item-id}/thumbnails
GET /groups/{group-id}/drive/items/{item-id}/thumbnails
GET /me/drive/items/{item-id}/thumbnails
GET /sites/{site-id}/drive/items/{item-id}/thumbnails
GET /users/{user-id}/drive/items/{item-id}/thumbnails
```

## Optional query parameters

This method supports the `$select`[OData query parameter](/en-us/graph/query-parameters) to customize the response.

Additionally, this method supports retrieving the thumbnail with the original orientation EXIF value and without the applied rotation by appending the `originalOrientation=true` query parameter. This is currently only supported on OneDrive Personal.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Response

If successful, this method returns a `200 OK` response code and collection of [ThumbnailSet](resources/thumbnailset) objects in the response body.

## Examples

### Example 1: Retrieve available thumbnails for an item in the current user's OneDrive

#### Request

The following example shows a request which retrieves available thumbnails for an item in the current user's OneDrive.

# [HTTP](#tab/http)
```msgraph
GET /me/drive/items/{item-id}/thumbnails
```

---

This returns an array of available **thumbnailSets** for the item. Any item in a drive can have zero or more thumbnails.

**Note:** You can use the *select* query string parameter to control which thumbnail sizes are returned in the **ThumbnailSet**. For example, `/thumbnails?select=medium` retrieves only the medium sized thumbnails.

#### Response

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
    {
      "id": "0",
      "small": { "height": 64, "width": 96, "url": "https://sn3302files..."},
      "medium": { "height": 117, "width": 176, "url": "https://sn3302files..."},
      "large": { "height": 533, "width": 800, "url": "https://sn3302files..."}
    }
  ]
}
```

### Example 2: Get a single thumbnail

Retrieve the metadata for a single thumbnail and size by addressing it directly in a request.

#### Request

# [HTTP](#tab/http)
```msgraph
GET /me/drive/items/{item-id}/thumbnails/{thumb-id}/{size}
```

---

##### Path parameters

| Name | Type | Description |
| --- | --- | --- |
| **item-id** | string | The unique identifier for the item referenced. |
| **thumb-id** | number | The index of the thumbnail, usually 0-4. If there is a custom thumbnail, its index is 0. |
| **size** | string | The size of the thumbnail requested. This can be one of the standard sizes listed below or a custom size. |

#### Response#

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "width": 100,
  "height": 100,
  "url": "https://onedrive.com/asd123a/asdjlkasjdkasdjlk.jpg"
}
```

### Example 3: Retrieve thumbnail binary content

You can directly retrieve the content of the thumbnail by requesting the **content** property of the thumbnail.

#### Request

# [HTTP](#tab/http)
```msgraph
GET /me/drive/items/{item-id}/thumbnails/{thumb-id}/{size}/content
```

---

#### Response

The service responds with a redirect to the thumbnail URL.

```http
HTTP/1.1 302 Found
Location: https://b0mpua-by3301.files.1drv.com/y23vmagahszhxzlcvhasdhasghasodfi
```

Thumbnail URLs are cache-safe. The URL will change, if the item changes in a way that requires a new thumbnail to be generated.

### Example 4: Getting thumbnails while listing DriveItems

If you are retrieving a list of DriveItem resources to display, you can use the *$expand* query string parameter to also include the thumbnails for those resources. This enables your app to retrieve thumbnails and items in a single request, instead of issuing many requests.

#### Request

# [HTTP](#tab/http)
```msgraph
GET /me/drive/items/{item-id}/children?$expand=thumbnails
```

---

#### Response

The service responses with the list of DriveItems and their thumbnails.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
    {
      "id": "182331E8-2788-4932-B52A-A6550577043F",
      "name": "my photo.jpg",
      "thumbnails": [
        {
          "small": { "width": 96,
                     "height": 96,
                     "url": "https://sn3302files..."
                   }
        }
      ]
    },
    {
      "id": "2D223953-A56B-4D9B-ADF3-13E7820673A2",
      "name": "presentation.pptx",
      "thumbnails": [
        {
          "small": { "width": 96,
                     "height": 96,
                     "url": "https://sn3302files..."
                   }
        }
      ]
    }
  ]
}
```

This table defines the possible thumbnail sizes. While you can request any arbitrary thumbnail size, the defined values are likely to exist and return a value quickly:

| Name | Resolution | Aspect Ratio | Description |
| --- | --- | --- | --- |
| `small` | 96 longest | Original | Small, highly compressed thumbnail cropped to a square aspect ratio. |
| `medium` | 176 longest | Original | Cropped to the standard item size for the OneDrive web view. |
| `large` | 800 longest | Original | Thumbnail with the longest edge resized to 800 pixels. |
| `smallSquare` | 96x96 | Square Crop | Small square thumbnail |
| `mediumSquare` | 176x176 | Square Crop | Small square thumbnail |
| `largeSquare` | 800x800 | Square Crop | Large square thumbnail |

### Example 5: Requesting custom thumbnail sizes

In addition to the defined sizes, your app can request a custom thumbnail size by specifying the dimensions of the thumbnail prefixed with `c`. For example if your app needs thumbnails that are 300x400, it can request that size like this:

#### Request

# [HTTP](#tab/http)
```msgraph
GET /me/drive/items/{item-id}/thumbnails?select=c300x400_crop
```

---

#### Response

Which responds with just the custom thumbnail size selected:

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "id": "0",
      "c300x400_crop": { "height": 300, "width": 400, "url": "https://sn3302files.onedrive.com/123"},
    }
  ]
}
```

You can specify the following options after the size of the thumbnail requested:

### Examples of custom identifiers

| Thumbnail identifier | Resolution | Aspect ratio | Description |
| --- | --- | --- | --- |
| c300x400 | Bounded by 300x400 box | Original | Generate a thumbnail that fits inside a 300x400 pixel box, maintaining aspect ratio |
| c300x400\_crop | 300x400 | Cropped | Generate a thumbnail that is 300x400 pixels. This works by resizing the image to fill the 300x400 box and cropping whatever spills outside the box. |

**Note:** The thumbnail returned may not exactly match the pixel dimensions that was requested, but will match the aspect ratio. In some cases, a larger thumbnail may be returned than was requested, if the thumbnail already exists and can easily be scaled to match the requested resolution.

## Remarks

**Note** In OneDrive for Business and SharePoint:

Using these calls to expand the thumbnails collection will not work:

- `GET /drive/root:/{item-path}?expand=children(expand=thumbnails)`
- `GET /drive/items/{item-id}/children?expand=thumbnails`

Thumbnails are not supported on SharePoint Server 2016.

### Error responses

See [Error Responses](/en-us/graph/errors) for more info about how errors are returned.

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/driveitem-list-thumbnails?view=graph-rest-beta&accept=text/markdown)
