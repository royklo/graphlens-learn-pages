---
ms.date: 2026-05-18T00:00:00.0000000Z
updated_at: 2026-05-22T00:35:00.0000000Z
git_commit_id: b0ed9f2bc1ec4d4e9edcc5459e558bac3ab8db82
---

# Create linkedResource - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [linkedResource](resources/linkedresource) object to associate a specified [task](resources/todotask) with an item in a partner application. For example, you can associate a task with an email item in Outlook that spurred the task, and you can create a **linkedResource** object to track its association.

You can also create a **linkedResource** object while [creating a todoTask](/en-us/graph/api/todotasklist-post-tasks?view=graph-rest-beta&amp;preserve-view=true&amp;tabs=http#examples).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

The following tables show the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

### Permissions acting on self

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Tasks.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Tasks.ReadWrite | Not available. |
| Application | Not supported. | Not supported. |

### Permissions acting on other users

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Tasks.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Tasks.ReadWrite | Not available. |
| Application | Tasks.ReadWrite.All | Not available. |

## HTTP request

Permissions to create a linkedResource in a task of the signed-in user:

```http
POST /me/todo/lists/{todoTaskListId}/tasks/{taskId}/linkedResources
```

Permissions to create a linkedResource in a task of another user:

```http
POST /users/{id|userPrincipalName}/todo/lists/{todoTaskListId}/tasks/{taskId}/linkedResources
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [linkedResource](resources/linkedresource) object.

The following table lists the properties that are required when you create the [linkedResource](resources/linkedresource).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Server generated Id for the linked entity Inherited from [entity](resources/entity) |
| webUrl | String | Deeplink to the linked entity |
| applicationName | String | Field indicating app name of the source that is sending the linked entity |
| displayName | String | Field indicating title of the linked entity. |
| externalId | String | Id of the object that is associated with this task on the third-party/partner system |

## Response

If successful, this method returns a `201 Created` response code and a [linkedResource](resources/linkedresource) object in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/todo/lists/dfsdc-f9dfdfs-dcsda9/tasks/e2dc-f9cce2-dce29/linkedResources
Content-Type: application/json

{
  "webUrl": "https://microsoft.com",
  "applicationName": "Microsoft",
  "displayName": "Microsoft",
  "externalId": "dk9cddce2-dce2-f9dd-e2dc-cdf9e2dccdf9"
}
```

---

### Response

**Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.linkedResource",
  "id": "f9cddce2-dce2-f9cd-e2dc-cdf9e2dccdf9",
  "webUrl": "http:://microsoft.com",
  "applicationName": "Microsoft",
  "displayName": "Microsoft",
  "externalId": "dk9cddce2-dce2-f9dd-e2dc-cdf9e2dccdf9"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/todotask-post-linkedresources?view=graph-rest-1.0&accept=text/markdown)
