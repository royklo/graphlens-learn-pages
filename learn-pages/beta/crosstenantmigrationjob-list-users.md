---
ms.date: 2025-10-30T00:00:00.0000000Z
updated_at: 2026-10-30T00:40:00.0000000Z
git_commit_id: 44a5673cc230ca288d5ca64724a96a0fe9b091e8
---

# List crossTenantMigrationTask objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [crossTenantMigrationTasks](resources/crosstenantmigrationtask) for users in a [crossTenantMigrationJob](resources/crosstenantmigrationjob).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CrossTenantContentMigration.Read.All | CrossTenantContentMigration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CrossTenantContentMigration.Read.All | CrossTenantContentMigration.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Microsoft 365 Migration Administrator
- Global Administrator

## HTTP request

```http
GET /solutions/migrations/crossTenantMigrationJobs/{crossTenantMigrationJobId}/users
```

## Optional query parameters

This method supports the `$select`, `$orderby`, `$count`, `$top`, and `$skiptoken`[OData query parameters](/en-us/graph/query-parameters) to customize the response. The `$orderby` query parameter sorts only the current page, `$count` returns the number of objects in the current page, and `$top` can reduce the page size but can't return more than 20 objects. To retrieve the next page, use the **@odata.nextLink** URL provided in the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [crossTenantMigrationTask](resources/crosstenantmigrationtask) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/migrations/crossTenantMigrationJobs/012ec4f4-df7e-41ae-ba95-6d7ccb8f74a1/users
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#solutions/migrations/crossTenantMigrationJobs('012ec4f4-df7e-41ae-ba95-6d7ccb8f74a1')/users",
  "value": [
    {
      "id": "6a88de8d-7027-44c1-8674-03f826aa1704",
      "lastUpdatedDateTime": "2025-11-06T11:25:36Z",
      "currentStatus": [
        {
          "service": "ODSP",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Meeting",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Teams",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Exchange",
          "status": "completed",
          "message": "",
          "errors": []
        }
      ]
    },
    {
      "id": "c2985880-2540-49ba-80fa-6ae6bf54dd5e",
      "lastUpdatedDateTime": "2025-11-06T11:25:24Z",
      "currentStatus": [
        {
          "service": "ODSP",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Meeting",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Teams",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Exchange",
          "status": "completed",
          "message": "",
          "errors": []
        }
      ]
    },
    {
      "id": "0d80f95f-c58b-47f6-97f1-cef88eea6909",
      "lastUpdatedDateTime": "2025-11-06T11:23:24Z",
      "currentStatus": [
        {
          "service": "ODSP",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Meeting",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Teams",
          "status": "completed",
          "message": "",
          "errors": []
        },
        {
          "service": "Exchange",
          "status": "completed",
          "message": "",
          "errors": []
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/crosstenantmigrationjob-list-users?view=graph-rest-1.0&accept=text/markdown)
