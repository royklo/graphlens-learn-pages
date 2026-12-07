---
ms.date: 2025-11-06T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# Update entraIdProtectionRiskyUserApproval - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [entraIdProtectionRiskyUserApproval](resources/entraidprotectionriskyuserapproval) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Lifecycle Workflows Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PUT /identityGovernance/entitlementManagement/controlConfigurations/entraIdProtectionRiskyUserApproval
Content-Type: application/json

{
  "isApprovalRequired": true,
  "minimumRiskLevel": "elevated"
}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [entraIdProtectionRiskyUserApproval](resources/entraidprotectionriskyuserapproval) object.

The following table shows the properties that can be updated for an [entraIdProtectionRiskyUserApproval](resources/entraidprotectionriskyuserapproval).

| Property | Type | Description |
| --- | --- | --- |
| isApprovalRequired | Boolean | Indicates whether approval is required for risky users. |
| minimumRiskLevel | riskLevel | The minimum risk level for which approval is required. The possible values are: `low`, `medium`, `high`, `hidden`, `none`, `unknownFutureValue`. |

## Response

If successful, this method returns a `200 OK` response code and an updated [entraIdProtectionRiskyUserApproval](resources/entraidprotectionriskyuserapproval) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/controlConfigurations/entraIdProtectionRiskyUserApproval
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.entraIdProtectionRiskyUserApproval",
  "id": "EntraIdProtectionRiskyUserApproval",
  "isApprovalRequired": true,
  "minimumRiskLevel": "medium"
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/entitlementManagement/controlConfigurations/$entity",
  "@odata.type": "#microsoft.graph.entraIdProtectionRiskyUserApproval",
  "id": "EntraIdProtectionRiskyUserApproval",
  "createdBy": "kayat@elmdev.com",
  "createdDateTime": "2025-10-29T09:50:23Z",
  "modifiedBy": "kayat@elmdev.com",
  "modifiedDateTime": "2025-10-32T03:45:28Z",
  "isApprovalRequired": true,
  "minimumRiskLevel": "medium"
}
```