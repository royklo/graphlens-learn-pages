---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-06-23T03:11:00.0000000Z
git_commit_id: f35c2b542fbd5c47328e8c801e7dc0b2a227b398
---

# List deployment audience members - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the [updatableAsset](resources/windowsupdates-updatableasset) resources that are members of a [deploymentAudience](resources/windowsupdates-deploymentaudience).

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
| Delegated (work or school account) | WindowsUpdates.Read.All | WindowsUpdates.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | WindowsUpdates.Read.All | WindowsUpdates.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Intune Administrator*, or *Windows Update Deployment Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
GET /admin//windows/updates/deploymentAudiences/{deploymentAudienceId}/members
```

**Note:** Only `$skipToken` is supported for paging. Client-driven paging isn't implemented.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [updatableAsset](resources/windowsupdates-updatableasset) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/windows/updates/deploymentAudiences/be0538f6-91d8-4b4a-8dbc-d6f9b70da20b/members
```

---

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.windowsUpdates.azureADDevice",
      "id": "fb95f07d-9e73-411d-99ab-7eca3a5122b1",
      "errors": [],
      "enrollment": {
          "feature": {
            "enrollmentState": "enrolled",
            "lastModifiedDateTime": "2024-01-31T23:34:50.3183446Z"
          },
          "quality": {
            "enrollmentState": "notEnrolled",
            "lastModifiedDateTime": "2024-03-31T23:34:50.3183446Z"
          },
          "driver": {
            "enrollmentState": "notEnrolled",
            "lastModifiedDateTime": "2024-03-31T23:34:50.3183446Z"
          }
      }
    }
  ]
}
```