---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-01-29T00:35:00.0000000Z
git_commit_id: 9cd11e83ad1f1cbd03e17fd0f583f23c95229a46
---

# List contentApprovals - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [contentApproval](resources/windowsupdates-contentapproval) objects and their properties.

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
GET /admin/windows/updates/updatePolicies/{updatePolicyId}/complianceChanges/microsoft.graph.windowsUpdates.contentApproval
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

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.windowsUpdates.contentApproval](resources/windowsupdates-contentapproval) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/windows/updates/updatePolicies/a7aa99c1-34a2-850c-5223-7816fde70713/complianceChanges/microsoft.graph.windowsUpdates.contentApproval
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
  "value": [
    {
      "@odata.type": "#microsoft.graph.windowsUpdates.contentApproval",
      "id": "bba2a340-1e32-b5ed-186e-678e16033319",
      "createdDateTime": "2020-06-09T10:00:00Z",
      "isRevoked": false,
      "updatePolicy": { "@odata.id": "updatePolicies/a7aa99c1-34a2-850c-5223-7816fde70713" },
      "content": {
          "@odata.type": "#microsoft.graph.windowsUpdates.catalogContent",
          "catalogEntry": { "id": "de41eaac-10ce-47bb-890e-300c81214929" }
      },
      "deploymentSettings": {
        "contentApplicability": {
          "offerWhileRecommendedBy": ["Microsoft"],
          "safeguard": {
            "disabledSafeguardProfiles": [
              {
                  "category": "likelyIssues"
              }
            ]
          }
        },
        "schedule": {
          "startDateTime": "2020-06-09T10:00:00Z",
          "gradualRollout": {
            "@odata.type": "#microsoft.graph.windowsUpdates.dateDrivenRolloutSettings",
            "endDateTime": "2020-06-16T10:00:00Z"
          }
        }
      },
      "deployments": [
          { "id": "89c97b65-86cd-45b2-afef-1e4b187f61ce" }
      ]
    }
  ]
}
```