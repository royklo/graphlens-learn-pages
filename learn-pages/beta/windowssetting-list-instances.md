---
ms.date: 2024-04-19T00:00:00.0000000Z
updated_at: 2026-06-06T00:39:00.0000000Z
git_commit_id: 079340ab74ca3ef01af41b529b67f9840cfdf402
---

# List instances - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [windowsSettingInstance](resources/windowssettinginstance) objects and their properties for a user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | UserWindowsSettings.Read | UserWindowsSettings.Read.All |
| Delegated (personal Microsoft account) | UserWindowsSettings.Read | Not available. |
| Application | Not supported. | Not supported. |

Note

- The calling user must be assigned the *Microsoft 365 Backup Administrator*[Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json).
- The `UserWindowsSettings.Read` permission allows the app to read the settings of only the signed-in user.
- The `UserWindowsSettings.Read.All` permission allows the app to read the settings of a specific user.

## HTTP request

For a specific user:

```http
GET /users/{user-id}@{tenant-id}/settings/windows/{windowsSettingId}/instances
```

Note

The `{tenant-id}` value must match the tenant ID of the calling user. To find your tenant ID, see [How to find your Microsoft Entra tenant ID](/en-us/entra/fundamentals/how-to-find-tenant).

For the signed-in user:

```http
GET /me/settings/windows/{windowsSettingId}/instances
```

## Optional query parameters

This method doesn't support OData query parameters to customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [windowsSettingInstance](resources/windowssettinginstance) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/settings/windows/{windowsSettingId}/instances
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
      "@odata.type": "#microsoft.graph.windowsSettingInstance",
      "id": "9715f1d9-49d1-4b94-041b-443ac419d417",
      "payload": "VGhpcyBpcyBqdXN0IGFuIGV4YW1wbGUh",
      "lastModifiedDateTime": "2024-10-31T23:30:41Z",
      "createdDateTime": "2024-02-12T19:34:35.223Z",
      "expirationDateTime": "2034-02-09T19:34:33.771Z"
    },
    {
      "@odata.type": "#microsoft.graph.windowsSettingInstance",
      "id": "6984732f-86b0-8e31-dc02-37fce0df6d61",
      "payload": "VGhpcyBpcyBhbm90aGVyIGp1c3QgYW4gZXhhbXBsZSE=",
      "lastModifiedDateTime": "2024-10-31T23:30:41Z",
      "createdDateTime": "2024-02-12T19:34:35.223Z",
      "expirationDateTime": "2034-02-09T19:34:33.771Z"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/windowssetting-list-instances?view=graph-rest-1.0&accept=text/markdown)
