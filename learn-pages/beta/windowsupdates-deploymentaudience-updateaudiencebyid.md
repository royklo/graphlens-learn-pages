---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# deploymentAudience: updateAudienceById - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the members and exclusions collections of a [deploymentAudience](resources/windowsupdates-deploymentaudience) with [updatableAsset](resources/windowsupdates-updatableasset) resources of the same type.

Adding an [azureADDevice](resources/windowsupdates-azureaddevice) to the members or exclusions collections of a deployment audience automatically creates a Microsoft Entra device object if it doesn't already exist.

If the same [updatableAsset](resources/windowsupdates-updatableasset) gets included in the **exclusions** and **members** collections of a **deploymentAudience**, deployment will not apply to that asset.

You can also use the method [updateAudience](windowsupdates-deploymentaudience-updateaudience) to update the **deploymentAudience**.

Note

This API has a [known issue](/en-us/graph/known-issues#accessing-and-updating-deployment-audiences-is-not-supported) related to deployments created via Intune.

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
POST /admin/windows/updates/deployments/{deploymentId}/audience/updateAudienceById
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply JSON representation of the parameters.

The following table shows the parameters that can be used with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| memberEntityType | String | The full type of the updatable assets. The possible values are: `#microsoft.graph.windowsUpdates.azureADDevice`, `#microsoft.graph.windowsUpdates.updatableAssetGroup`. |
| addMembers | String collection | List of identifiers corresponding to the updatable assets to add as members of the deployment audience. |
| removeMembers | String collection | List of identifiers corresponding to the updatable assets to remove as members of the deployment audience. |
| addExclusions | String collection | List of identifiers corresponding to the updatable assets to add as exclusions from the deployment audience. |
| removeExclusions | String collection | List of identifiers corresponding to the updatable assets to remove as exclusions from the deployment audience. |

## Response

If successful, this action returns a `202 Accepted` response code. It doesn't return anything in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/admin/windows/updates/deployments/b5171742-1742-b517-4217-17b5421717b5/audience/updateAudienceById
Content-Type: application/json

{
  "memberEntityType": "String",
  "addMembers": [
    "String"
  ],
  "removeMembers": [
    "String"
  ],
  "addExclusions": [
    "String"
  ],
  "removeExclusions": [
    "String"
  ]
}
```

---

### Response

```http
HTTP/1.1 202 Accepted
```