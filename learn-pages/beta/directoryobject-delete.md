---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-04-07T22:18:00.0000000Z
git_commit_id: 9457d214a76a937894f10214bc7813882bbde483
---

# Delete directoryObject - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a directory object, for example, a group, user, application, or service principal.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

The following table shows the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [application](resources/application) | Application.ReadWrite.All | Not supported. | Application.ReadWrite.All |
| [group](resources/group) | Group.ReadWrite.All | Not supported. | Group.ReadWrite.All |
| [servicePrincipal](resources/serviceprincipal) | Application.ReadWrite.All | Not supported. | Application.ReadWrite.All |
| [user](resources/user) | User.ReadWrite.All | Not supported. | User.ReadWrite.All |

## HTTP request

```http
DELETE /directoryObjects/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/directoryObjects/ffab4dce-9b82-49a6-b7c7-1a143106598c
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/directoryobject-delete?view=graph-rest-1.0&accept=text/markdown)
