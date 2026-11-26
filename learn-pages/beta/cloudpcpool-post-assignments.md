---
ms.date: 2026-03-23T00:00:00.0000000Z
updated_at: 2026-05-27T01:15:00.0000000Z
git_commit_id: 757a047b6002f603cd3846af4e4c9fd46e8fc325
---

# Create cloudPcPoolAssignment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [cloudPcPoolAssignment](resources/cloudpcpoolassignment) for a [cloudPcPool](resources/cloudpcpool).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/cloudPcPools/{cloudPcPool-id}/assignments
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of a [cloudPcPoolAssignment](resources/cloudpcpoolassignment) object. Use `#microsoft.graph.cloudPcAgentPoolUserAssignment` as the **@odata.type**.

The following table lists the properties that are required when you create a [cloudPcPoolAssignment](resources/cloudpcpoolassignment).

| Property | Type | Description |
| --- | --- | --- |
| @odata.type | String | Required. The type of assignment. Use `#microsoft.graph.cloudPcAgentPoolUserAssignment`. |
| userPrincipalId | String | Required. The unique identifier of the user principal. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudPcPoolAssignment](resources/cloudpcpoolassignment) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudPcPools/a1b2c3d4-e5f6-7890-abcd-ef1234567890/assignments
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.cloudPcAgentPoolUserAssignment",
  "userPrincipalId": "f6a7b8c9-d0e1-2345-f678-901234567890"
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
  "@odata.type": "#microsoft.graph.cloudPcAgentPoolUserAssignment",
  "id": "cloudPcPoolAssignmentId",
  "userPrincipalId": "f6a7b8c9-d0e1-2345-f678-901234567890"
}
```