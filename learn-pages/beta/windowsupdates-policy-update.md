---
ms.date: 2026-02-05T00:00:00.0000000Z
updated_at: 2026-10-23T00:41:00.0000000Z
git_commit_id: ac55420c62dedb229f52ac963c7fbc629c4adcb3
---

# Update policy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [policy](resources/windowsupdates-policy) object.

You can use this method with the following child object types: [driverUpdatePolicy](resources/windowsupdates-driverupdatepolicy), [featureUpdatePolicy](resources/windowsupdates-featureupdatepolicy), and [qualityUpdatePolicy](resources/windowsupdates-qualityupdatepolicy).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | WindowsUpdates.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | WindowsUpdates.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Intune Administrator*, or *Windows Update Deployment Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
PATCH /admin/windows/updates/policies/{policyId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

Specify the concrete type in the `@odata.type` property. Supported values include `#microsoft.graph.windowsUpdates.driverUpdatePolicy`, `#microsoft.graph.windowsUpdates.featureUpdatePolicy`, and `#microsoft.graph.windowsUpdates.qualityUpdatePolicy`.

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| approvalRules | [microsoft.graph.windowsUpdates.approvalRule](resources/windowsupdates-approvalrule) collection | The approved rule of the policy that determines which published content matches the rule on an ongoing basis. Optional. |
| description | String | The policy description. The maximum length is 1,500 characters. Optional. |
| displayName | String | The policy display name. The maximum length is 200 characters. Optional. |

## Response

If successful, this method returns a `200 OK` response code and an updated [microsoft.graph.windowsUpdates.policy](resources/windowsupdates-policy) object in the response body.

## Examples

### Request

The following example shows how to update a quality update policy.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/admin/windows/updates/policies/f316bfd9-c84e-a334-cebe-071d3c64b2c1
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdatePolicy",
  "displayName": "Patch Tuesday Test",
  "description": "Quality update policy to test upcoming Patch Tuesday updates",
  "approvalRules": [
    {
      "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdateApprovalRule",
      "deferralInDays": 0,
      "classification": "nonSecurity",
      "cadence": "outOfBand"
    }
  ]
}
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
  "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdatePolicy",
  "displayName": "Patch Tuesday Test",
  "description": "Quality update policy to test upcoming Patch Tuesday updates",
  "approvalRules": [
    {
      "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdateApprovalRule",
      "deferralInDays": 0,
      "classification": "nonSecurity",
      "cadence": "outOfBand"
    }
  ],
  "id": "f316bfd9-c84e-a334-cebe-071d3c64b2c1",
  "createdDateTime": "2020-06-09T10:00:00Z",
  "lastModifiedDateTime": "2020-06-09T10:00:00Z"
}
```