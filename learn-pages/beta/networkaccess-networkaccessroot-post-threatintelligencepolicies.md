---
ms.date: 2025-06-05T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# Create threatIntelligencePolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [threatIntelligencePolicy](resources/networkaccess-threatintelligencepolicy) object.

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
POST /networkAccess/threatIntelligencePolicies
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.networkaccess.threatIntelligencePolicy](resources/networkaccess-threatintelligencepolicy) object.

You can specify the following properties when creating a **threatIntelligencePolicy**.

| Property | Type | Description |
| --- | --- | --- |
| name | String | The display name of the threat intelligence policy. Inherited from [microsoft.graph.networkaccess.policy](resources/networkaccess-policy). Required. |
| description | String | A description of the threat intelligence policy. Inherited from [microsoft.graph.networkaccess.policy](resources/networkaccess-policy). Optional. |
| version | String | The version of the policy, used for tracking changes. Inherited from [microsoft.graph.networkaccess.policy](resources/networkaccess-policy). Required. |
| settings | [microsoft.graph.networkaccess.threatIntelligencePolicySettings](resources/networkaccess-threatintelligencepolicysettings) | Settings that define how the threat intelligence policy operates and evaluates threats. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.networkaccess.threatIntelligencePolicy](resources/networkaccess-threatintelligencepolicy) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/networkAccess/threatIntelligencePolicies
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.threatIntelligencePolicy",
  "name": "Malicious Domains Policy",
  "description": "Policy to block traffic to known malicious domains based on threat intelligence",
  "version": "1.0",
  "settings": {
    "@odata.type": "microsoft.graph.networkaccess.threatIntelligencePolicySettings",
    "defaultAction": "block"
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
  "@odata.type": "#microsoft.graph.networkaccess.threatIntelligencePolicy",
  "id": "b8521f33-fa6d-a78b-308c-b6dfdf1c1798",
  "name": "Malicious Domains Policy",
  "description": "Policy to block traffic to known malicious domains based on threat intelligence",
  "version": "1.0",
  "kind": "domainReputation",
  "lastModifiedDateTime": "2025-06-16T14:30:51Z",
  "settings": {
    "@odata.type": "microsoft.graph.networkaccess.threatIntelligencePolicySettings",
    "defaultAction": "block"
  }
}
```