---
ms.date: 2025-11-26T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# List environments - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get all [environment](resources/security-environment) objects associated with a [zone](resources/security-zone) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Zone.Read.All | Zone.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Zone.Read.All | Zone.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Security Administrator
- Global Reader
- Security Reader

## HTTP request

```http
GET /security/zones/{zoneId}/environments
```

## Optional query parameters

This method supports the `$select`, `$filter`, `$count`, `$orderby`, `$top`, and `$skip` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters). The default and maximum page sizes are 1,000 environment objects.

The following table lists the `$filter` and `$orderby` query support for each property.

| Property | $filter operators | $orderby |
| --- | --- | --- |
| id | `eq`, `contains` | ✓ |
| kind | `eq`, `in` | ✓ |

The following table shows example query patterns.

| Query pattern | Example |
| --- | --- |
| Filter by environment kind | `$filter=kind eq 'azureSubscription'` |
| Filter by multiple kinds | `$filter=kind in ('azureSubscription', 'awsAccount')` |
| Filter by ID pattern | `$filter=contains(id, '123')` |
| Order by kind then ID | `$orderby=kind asc,id asc` |
| Pagination | `$top=10&$skip=20&$count=true` |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.environment](resources/security-environment) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/security/zones/05cfec937c214892a14448562ef4bf4a/environments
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
  "@odata.context": "https://graph.microsoft.com/beta/security/zones/$metadata#environments",
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.environment",
      "kind": "awsAccount",
      "id": "181994123251"
    },
    {
      "@odata.type": "#microsoft.graph.security.environment",
      "kind": "awsAccount",
      "id": "326438728454"
    },
    {
      "@odata.type": "#microsoft.graph.security.environment",
      "kind": "azureSubscription",
      "id": "/subscriptions/02687862-a843-4846-81f0-efe9ef244daa"
    },
    {
      "@odata.type": "#microsoft.graph.security.environment",
      "kind": "gcpProject",
      "id": "69483221284"
    }
  ]
}
```