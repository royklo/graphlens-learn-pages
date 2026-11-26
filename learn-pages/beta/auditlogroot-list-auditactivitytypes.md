---
ms.date: 2025-08-13T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# List auditActivityType objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Gets a list of all of the possible audit log types and which services they come from as defined in the [auditActivityType](resources/auditactivitytype) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AuditLog.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AuditLog.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Reports Reader
- Security Administrator
- Security Reader

## HTTP request

```http
GET /auditLogs/auditActivityTypes
```

## Optional query parameters

This method supports the `$filter`[OData query parameter](/en-us/graph/query-parameters) to help customize the response. You can apply `$filter` on one or more of the following properties of the [auditActivityType](resources/auditactivitytype) resource. For general information, see [OData query parameters](/en-us/graph/query-parameters). You may also apply the `$top` query parameter to limit the number of results returned to a specific number. The default and max `$top` parameter is 1000 records.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [auditActivityType](resources/auditactivitytype) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/auditLogs/auditActivityTypes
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
      "id": "5e4a4c2e-a73b-480f-8814-da14ae15c111",
      "category": "Policy",
      "service": "Core Directory",
      "activity": "Add policy"
    },
    {
      "id": "22fa1ff9-4b44-45f6-9e3a-7e60e5e4f1da",
      "category": "Device",
      "service": "Core Directory",
      "activity": "Add registered owner to device"
    },
    {
      "id": "787c3421-526d-470e-9b95-72531b70dddd",
      "category": "Device",
      "service": "Core Directory",
      "activity": "Add registered users to device"
    },
    {
      "id": "1b5b8548-7e90-4780-9da0-7ba53cea0241",
      "category": "RoleManagement",
      "service": "Core Directory",
      "activity": "Add role from template"
    }
  ]
}
```