---
ms.date: 2026-05-07T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# Get correlatedIdentity - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a [correlatedIdentity](resources/correlatedidentity) object from an [identityCorrelation](resources/identitycorrelation) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ProvisioningLog.Read.All | AuditLog.Read.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ProvisioningLog.Read.All | AuditLog.Read.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Enterprise Application Owner
- Application Administrator
- Cloud Application Administrator
- Hybrid Identity Administrator
- Global Reader
- Reports Reader
- Security Administrator
- Security Operator
- Security Reader

## HTTP request

```http
GET /reports/correlations/{identityCorrelationId}/identities/{correlatedIdentityId}
```

## Optional query parameters

Not supported.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [correlatedIdentity](resources/correlatedidentity) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/reports/correlations/{identityCorrelationId}/identities/{correlatedIdentityId}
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
  "@odata.type": "#microsoft.graph.correlatedIdentity",
  "id": "a3f7b2c1-4e89-4d6a-b5c8-9e2f1a7d3b60",
  "correlatedDateTime": "2026-05-01T01:27:00Z",
  "sourceIdentity": {
    "anchor": {
      "name": "objectId",
      "value": "jamie998877"
    },
    "matchingProperty": {
      "name": "userPrincipalName",
      "value": "jamie@contoso.com"
    },
    "identityType": "user",
    "details": {}
  },
  "targetIdentity": {
    "anchor": {
      "name": "id",
      "value": "d8e4c6a2-7f13-4b95-a1d9-5c3e8b6f2a74"
    },
    "matchingProperty": {
      "name": "upn",
      "value": "jamie@contoso.com"
    },
    "identityType": "urn:ietf:params:scim:schemas:extension:enterprise:2.0:User",
    "details": {}
  },
  "status": "correlatedAssigned",
  "error": null
}
```