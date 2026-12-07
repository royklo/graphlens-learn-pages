---
ms.date: 2025-03-27T00:00:00.0000000Z
updated_at: 2025-10-22T01:35:00.0000000Z
git_commit_id: 14374ac356e9b08e860a21c5c41f398a04227c0d
---

# List roles - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of all the [roles](resources/engagementrole) that can be assigned in Viva Engage.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EngagementRole.Read.All | EngagementRole.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EngagementRole.Read.All | EngagementRole.ReadWrite.All |

## HTTP request

```http
GET /employeeExperience/roles
```

## Optional query parameters

This method supports the `$filter` (`eq`), `$select`, `$top`, and `$count` OData query parameters. For general information, see [OData query parameters](/en-us/graph/query-parameters). Only the **displayName** and **id** properties support the `$filter` parameter.

The following table shows how you can use OData query parameters with this API.

| Description | HTTP request |
| --- | --- |
| Get the first 10 roles and include the count of total roles | `GET /employeeExperience/roles?$top=10&$count=true` |
| Filter roles by the display name `Network Admin` | `GET /employeeExperience/roles?$filter=displayName eq 'Network Admin'` |
| Get only the **id** and **displayName** properties for a list of roles | `GET /employeeExperience/roles?$select=id,displayName` |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [engagementRole](resources/engagementrole) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/employeeExperience/roles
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#employeeExperience/roles",
  "value": [
    {
            "id": "ec759127-089f-4f91-8dfc-03a30b51cb38",
            "displayName": "Network Admin"
        },
        {
            "id": "966b8ec4-6457-4f22-bd3c-5a2520e98f4a",
            "displayName": "Verified Admin"
        },
        {
            "id": "77aa47ad-96fe-4ecc-8024-fd1ac5e28f17",
            "displayName": "Corporate Communicator"
        }
  ]
}
 
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/employeeexperience-list-roles?view=graph-rest-1.0&accept=text/markdown)
