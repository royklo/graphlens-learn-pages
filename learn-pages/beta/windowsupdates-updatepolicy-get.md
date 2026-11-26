---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-01-29T00:35:00.0000000Z
git_commit_id: 9cd11e83ad1f1cbd03e17fd0f583f23c95229a46
---

# Get updatePolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of an [updatePolicy](resources/windowsupdates-updatepolicy) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | WindowsUpdates.Read.All | WindowsUpdates.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | WindowsUpdates.Read.All | WindowsUpdates.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Intune Administrator*, or *Windows Update Deployment Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
GET /admin/windows/updates/updatePolicies/{updatePolicyId}
```

## Optional query parameters

This method supports the `$select`, `$filter`, `$count`, and `$top` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.windowsUpdates.updatePolicy](resources/windowsupdates-updatepolicy) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/windows/updates/updatePolicies/a7aa99c1-34a2-850c-5223-7816fde70713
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
  "value": {
    "@odata.type": "#microsoft.graph.windowsUpdates.updatePolicy",
    "id": "a7aa99c1-34a2-850c-5223-7816fde70713",
    "audience": {
      "@odata.id": "deploymentAudiences/1"
    },
    "complianceChanges": [
      {
        "@odata.type": "#microsoft.graph.windowsUpdates.contentApproval"
      }
    ],
    "complianceChangeRules": [
      {
        "@odata.type": "#microsoft.graph.windowsUpdates.contentApprovalRule",
        "contentFilter": {
            "@odata.type": "#microsoft.graph.windowsUpdates.driverUpdateFilter"
        },
        "durationBeforeDeploymentStart": "P7D",
        "createdDateTime": "2020-06-09T10:00:00Z",
        "lastEvaluatedDateTime": "2020-06-09T10:00:00Z",
        "lastModifiedDateTime": "2020-06-09T10:00:00Z"
      }
    ],
    "deploymentSettings": {
      "@odata.type": "microsoft.graph.windowsUpdates.deploymentSettings",
      "schedule": {
        "gradualRollout": {
          "@odata.type": "#microsoft.graph.windowsUpdates.rateDrivenRolloutSettings",
          "durationBetweenOffers": "P1D",
          "devicePerOffer": 1000
        }
      }
    }
  }
}
```