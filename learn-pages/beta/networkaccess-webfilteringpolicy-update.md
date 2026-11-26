---
ms.date: 2026-09-09T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: c1767d726b9b68c43ca280c570bb50c6ddd12060
---

# Update webFilteringPolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update a [webFilteringPolicy](resources/networkaccess-webfilteringpolicy).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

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
PATCH /networkAccess/webFilteringPolicies/{webFilteringPolicyId}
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
| description | String | The description of the object. |
| name | String | The display name of the object. |
| settings | [microsoft.graph.networkaccess.webFilteringPolicySettings](resources/networkaccess-webfilteringpolicysettings) | The settings for the object. |
| version | String | The version of the object. |

## Response

If successful, this method returns a `200 OK` response code and an updated [microsoft.graph.networkaccess.webFilteringPolicy](resources/networkaccess-webfilteringpolicy) object in the response body.

## Examples

### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/networkAccess/webFilteringPolicies/bb1d249e-0691-477c-aae4-adfca179746a
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.webFilteringPolicy",
  "name": "Block social networking sites",
  "description": "Blocks access to selected social networking destinations",
  "version": "1.0",
  "settings": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringPolicySettings",
    "defaultAction": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringActionAllow"
    }
  }
}
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.webFilteringPolicy",
  "id": "252156ed-6901-389c-4cba-f4aa8856a307",
  "name": "Block social networking sites",
  "description": "Blocks access to selected social networking destinations",
  "version": "1.0",
  "lastModifiedDateTime": "2026-09-09T08:53:02Z",
  "settings": {
    "@odata.type": "#microsoft.graph.networkaccess.webFilteringPolicySettings",
    "defaultAction": {
      "@odata.type": "#microsoft.graph.networkaccess.webFilteringActionAllow"
    }
  }
}
```