---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# resourcePolicyConfiguration: getFederatedIdentityCredentialSubject - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Compute the federated identity credential subject for a candidate application.

This function is side-effect-free. It doesn't set the configured application ID, activate privileged reads, or persist or enumerate applications. Configure the application's federated identity credential with the returned subject, then update **privilegedReadSetting.appId** separately to activate it.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyConfiguration.Read.All | ResourcePolicyConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyConfiguration.Read.All | ResourcePolicyConfiguration.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
GET /admin/resourcePolicy/configuration/getFederatedIdentityCredentialSubject(appId='{appId}')
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Function parameters

| Parameter | Type | Description |
| --- | --- | --- |
| appId | String | Required. The candidate application's client ID for which to compute a federated identity credential subject. |

## Response

If successful, this function returns `200 OK` and the computed String value in the response body.

## Examples

### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/configuration/getFederatedIdentityCredentialSubject(appId='47f68495-2543-41f3-85cd-bfa4da6c615a')
```

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": "/eid1/c/pub/t/vbFgEjU6tkaqrkUXHnoJ6w/a/AwAAAAAAAADAAAAAAAAAAA/47f68495-2543-41f3-85cd-bfa4da6c615a"
}
```