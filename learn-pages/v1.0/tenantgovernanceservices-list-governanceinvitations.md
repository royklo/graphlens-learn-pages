---
ms.date: 2026-08-13T00:00:00.0000000Z
updated_at: 2026-10-28T00:48:00.0000000Z
git_commit_id: 70e42995c9d061fcde61d34397f0a02e0d5dd234
---

# List governanceInvitations - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of the [governanceInvitation](resources/tenantgovernanceservices-governanceinvitation) objects and their properties. This API method returns all governance invitations where the calling tenant is either the governing tenant or the governed tenant.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TenantGovernance-Invitation.Read.All | TenantGovernance-Invitation.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TenantGovernance-Invitation.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). The following least privileged roles are supported for this operation.

- Tenant Governance Administrator
- Tenant Governance Relationship Administrator
- Global Reader
- Tenant Governance Reader
- Tenant Governance Relationship Reader

## HTTP request

```http
GET /directory/tenantGovernance/governanceInvitations
```

## Optional query parameters

This method supports the `$filter`, `$orderby`, `$top` and `$skip` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [governanceInvitation](resources/tenantgovernanceservices-governanceinvitation) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/v1.0/directory/tenantGovernance/governanceInvitations
```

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
      "@odata.type": "#microsoft.graph.governanceInvitation",
      "id": "aaaaaaaa-0000-1111-2222-bbbbbbbbbbbb",
      "governingTenantId": "aaaabbbb-0000-cccc-1111-dddd2222eeee",
      "governedTenantId": "bbbbcccc-1111-dddd-2222-eeee3333ffff",
      "governingTenantName": "Contoso, Inc",
      "governedTenantName": "Fabrikam",
      "createdDateTime": "2026-01-01T18:25:09.4212828Z",
      "expirationDateTime": "2026-01-31T18:25:09.4212828Z"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/tenantgovernanceservices-list-governanceinvitations?view=graph-rest-beta&accept=text/markdown)
