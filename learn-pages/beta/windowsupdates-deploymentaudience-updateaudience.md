---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-03-07T00:41:00.0000000Z
git_commit_id: 7aeb175f9acc83ac0608d5c0e9410a73e2486c6f
---

# deploymentAudience: updateAudience - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the **members** and **exclusions** relationships of a [deploymentAudience](resources/windowsupdates-deploymentaudience).

Adding an [azureADDevice](resources/windowsupdates-azureaddevice) to the **members** or **exclusions** collections of a deployment audience automatically creates a Microsoft Entra device object, if it doesn't already exist.

If the same [updatableAsset](resources/windowsupdates-updatableasset) gets included in the **exclusions** and **members** collections of a **deploymentAudience**, the deployment doesn't apply to that asset.

If all **updatableAsset** objects are the same type, you can also use the method [updateAudienceById](windowsupdates-deploymentaudience-updateaudiencebyid) to update the **deploymentAudience**.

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
POST /admin/windows/updates/deploymentAudiences/{deploymentAudienceId}/updateAudience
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
| addMembers | [microsoft.graph.windowsUpdates.updatableAsset](resources/windowsupdates-updatableasset) collection | List of [updatableAsset](resources/windowsupdates-updatableasset) resources to add as members of the deployment audience. |
| removeMembers | [microsoft.graph.windowsUpdates.updatableAsset](resources/windowsupdates-updatableasset) collection | List of updatable assets to remove as members of the deployment audience. |
| addExclusions | [microsoft.graph.windowsUpdates.updatableAsset](resources/windowsupdates-updatableasset) collection | List of updatable assets to add as exclusions from the deployment audience. |
| removeExclusions | [microsoft.graph.windowsUpdates.updatableAsset](resources/windowsupdates-updatableasset) collection | List of updatable assets to remove as exclusions from the deployment audience. |

## Response

If successful, this action returns a `202 Accepted` response code. It doesn't return anything in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/admin/windows/updates/deploymentAudiences/2d477566-6976-4c2d-97eb-d2acd1c2864e/updateAudience
Content-Type: application/json

{
  "addMembers": [
    {
      "@odata.type": "#microsoft.graph.windowsUpdates.azureADDevice",
      "id": "String (identifier)"
    }
  ],
}
```

---

### Response

```http
HTTP/1.1 202 Accepted
```