---
ms.date: 2026-02-05T00:00:00.0000000Z
updated_at: 2026-10-23T00:41:00.0000000Z
git_commit_id: ac55420c62dedb229f52ac963c7fbc629c4adcb3
---

# Create policyApproval - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [policyApproval](resources/windowsupdates-policyapproval) object.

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
POST /admin/windows/updates/policies/{policyId}/approvals
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [policyApproval](resources/windowsupdates-policyapproval) object.

You can specify the following properties when you create a **policyApproval**.

| Property | Type | Description |
| --- | --- | --- |
| catalogEntryId | String | The catalog entry ID to approve. Required. |
| startDateTime | DateTimeOffset | The date and time when the approved content can start being offered. If omitted, the service uses the current time. Optional. |
| status | [windowsUpdates.approvalStatus](resources/enums-windowsupdates#approvalstatus-values) | The approval status. The possible values are: `approved`, `suspended`, `unknownFutureValue`. When creating an approval, the value must be `approved`. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.windowsUpdates.policyApproval](resources/windowsupdates-policyapproval) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/admin/windows/updates/policies/ab3a53f0-f7aa-10b1-04d4-8680584cbbb6/approvals
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.windowsUpdates.policyApproval",
  "catalogEntryId": "1d8864c1-531f-4d5b-8225-8653ef4316d8",
  "startDateTime": "2026-10-05T12:00:00Z",
  "status": "approved"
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
  "@odata.type": "#microsoft.graph.windowsUpdates.policyApproval",
  "approvedBy": "user",
  "catalogEntryId": "1d8864c1-531f-4d5b-8225-8653ef4316d8",
  "createdDateTime": "2026-10-02T10:00:00Z",
  "id": "ab3a53f0-f7aa-10b1-04d4-8680584cbbb6",
  "lastModifiedDateTime": "2026-10-02T10:00:00Z",
  "startDateTime": "2026-10-05T12:00:00Z",
  "status": "approved"
}
```