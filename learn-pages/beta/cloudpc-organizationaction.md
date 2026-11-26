---
ms.date: 2026-02-12T00:00:00.0000000Z
updated_at: 2026-07-22T00:35:00.0000000Z
git_commit_id: 90616977f0d6d87f723eece4b4aaf3babd00aabe
---

# cloudPC: organizationAction - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Trigger a Cloud PC organization action.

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
| Application | Not supported. | Not supported. |

## HTTP request

To trigger a Cloud PC organization action using delegated permission:

```http
POST /deviceManagement/virtualEndpoint/organizationAction
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table shows the parameter that you can use with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| actionType | [cloudPcOrganizationActionType](resources/cloudpcorganizationactiondetail#cloudpcorganizationactiontype-values) | The action type. Possible values are `activate`, `deactivate`, and `unknownFutureValue`. Required. |

## Response

If successful, this method returns a `200 OK` response code and a [cloudPcOrganizationActionDetail](resources/cloudpcorganizationactiondetail) object in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/organizationAction
Content-Type: application/json

{
  "actionType": "activate"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#microsoft.graph.cloudPcOrganizationActionDetail",
  "actionType": "activate",
  "status": "inProgress",
  "errorDescription": null
}
```