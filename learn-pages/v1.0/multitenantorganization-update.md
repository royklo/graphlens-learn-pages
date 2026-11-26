---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2026-07-03T00:37:00.0000000Z
git_commit_id: 88bd129b06bfefd0fbd94e7f079ce2afed03963f
---

# Update multiTenantOrganization - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a multitenant organization.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | MultiTenantOrganization.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | MultiTenantOrganization.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Security Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /tenantRelationships/multiTenantOrganization
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Display name of the multitenant organization. Optional. |
| description | String | Description of the multitenant organization. Optional. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

The following example updates the description and display name for a multitenant organization.

### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/tenantRelationships/multiTenantOrganization
Content-Type: application/json

{
  "displayName": "Contoso organization",
  "description": "Multitenant organization between Contoso, Fabrikam, and Woodgrove Bank"
}
```

---

### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/multitenantorganization-update?view=graph-rest-beta&accept=text/markdown)
