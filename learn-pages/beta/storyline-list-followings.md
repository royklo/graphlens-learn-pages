---
ms.date: 2026-02-06T00:00:00.0000000Z
updated_at: 2026-04-15T04:41:00.0000000Z
git_commit_id: 6aa6205757d4f15507375c60f4a442f6a2381b9a
---

# List following objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of users whose [storyline](resources/storyline) the specified user is currently following.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Storyline.Read.All | Storyline.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /users/{user-id}/employeeExperience/storyline/followings
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [storylineFollowing](resources/storylinefollowing) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/users/b3c29da7-ff83-4a92-b14e-7c91fe830b96/employeeExperience/storyline/followings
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#users('b3c29da7-ff83-4a92-b14e-7c91fe830b96')/employeeExperience/storyline/followings",
  "@odata.count": 3,
  "value": [
    {
      "id": "e7f439cd-2e84-4b15-a903-f6d82a7b9c21",
      "following": {
        "group": null,
        "audience": null,
        "application": null,
        "user": {
          "@odata.type": "#microsoft.graph.userIdentity",
          "displayName": "Cameron",
          "id": "e7f439cd-2e84-4b15-a903-f6d82a7b9c21",
          "userPrincipalName": "cameron@contoso.com"
        }
      }
    },
    {
      "id": "d4b89c76-3f8e-4a15-9c72-8e5f6b3d91a2",
      "following": {
        "user": {
          "@odata.type": "#microsoft.graph.userIdentity",
          "displayName": "Taylor",
          "id": "d4b89c76-3f8e-4a15-9c72-8e5f6b3d91a2",
          "userPrincipalName": "taylor@contoso.com"
        }
      }
    },
    {
      "id": "a8c55d92-1374-4e68-bb9f-3c8d7e924156",
      "following": {
        "user": {
          "@odata.type": "#microsoft.graph.userIdentity",
          "displayName": "Jordan",
          "id": "a8c55d92-1374-4e68-bb9f-3c8d7e924156",
          "userPrincipalName": "jordan@contoso.com"
        }
      }
    }
  ]
}
```