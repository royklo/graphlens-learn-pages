---
ms.date: 2026-01-26T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# Create cloudFirewallPolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [cloudFirewallPolicy](resources/networkaccess-cloudfirewallpolicy) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
POST /networkAccess/cloudFirewallPolicies
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [cloudFirewallPolicy](resources/networkaccess-cloudfirewallpolicy) object.

You can specify the following properties when creating a **cloudFirewallPolicy**.

| Property | Type | Description |
| --- | --- | --- |
| name | String | A unique display name for the policy. Required. |
| description | String | A description of the policy. Optional. |
| settings | [microsoft.graph.networkaccess.cloudFirewallPolicySettings](resources/networkaccess-cloudfirewallpolicysettings) | Configuration settings for the policy, including the default action. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudFirewallPolicy](resources/networkaccess-cloudfirewallpolicy) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/networkAccess/cloudFirewallPolicies
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.cloudFirewallPolicy",
  "name": "Block unauthorized egress",
  "description": "Policy to block unauthorized outbound connections",
  "settings": {
    "defaultAction": "allow"
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.cloudFirewallPolicy",
  "id": "e3692831-a554-4507-8a60-681a8066eb39",
  "name": "Block unauthorized egress",
  "description": "Policy to block unauthorized outbound connections",
  "version": "1.0.0",
  "lastModifiedDateTime": "2025-02-11T16:11:41Z",
  "settings": {
    "defaultAction": "allow"
  }
}
```