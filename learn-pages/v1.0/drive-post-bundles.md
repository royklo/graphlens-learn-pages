---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-01-20T00:42:00.0000000Z
git_commit_id: 95d7af85c5f764184d64f57848d952a555b28d2f
---

# Create bundle - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Add a new [bundle](resources/bundle) to the user's drive.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Files.ReadWrite | Files.ReadWrite.All |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /drive/bundles
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of the bundle to be created.

## Response

If the request is successful, the [driveItem](resources/driveitem) representing the newly created bundle will be returned.

For information about error responses, see [Error responses](/en-us/graph/errors).

## Examples

### Example 1: Create a bundle

The following example shows how to create a basic new bundle. This request will create a new bundle named `Just some files` and add two existing items to the bundle. This bundle can be used to share a collection of files with other users without sharing the folder those items are stored in.

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/drive/bundles
Content-Type: application/json

{
  "name": "Just some files",
  "@microsoft.graph.conflictBehavior" : "rename",
  "bundle": { },
  "children": [
    { "id": "1234asdf" },
    { "id": "1234qwerty" }
  ]
}
```

---

#### Response

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": "1234321!abc",
  "name": "Just some files",
  "bundle": {
    "childCount": 2
  }
}
```

The response object shown here might be shortened for readability.

### Example 2: Create an album

The request to create a new photo album is similar, although inside the bundle facet, the album property is set to a non-null value.

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/drive/bundles
Content-Type: application/json

{
  "name": "My Day at the Beach",
  "@microsoft.graph.conflictBehavior" : "rename",
  "bundle": { "album": {} },
  "children": [
    { "id": "1234asdf" }
  ]
}
```

---

#### Response

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": "1234321!abc",
  "name": "Just some files",
  "bundle": {
    "childCount": 2,
    "album": { }
 }
}
```

The response object shown here might be shortened for readability.

If *@microsoft.graph.conflictBehavior* is set to **rename** and a bundle with the same name already exists, the new bundle name will be updated to be unique. OneDrive will append a number to the end of the bundle name.

For example, `My Day at the Beach` would be renamed `My Day at the Beach 1`. If `My Day at the Beach 1` is taken, then the number would be incremented again until a unique bundle name is discovered.

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/drive-post-bundles?view=graph-rest-beta&accept=text/markdown)
